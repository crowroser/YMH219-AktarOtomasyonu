using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace Aktar.Business.Services;

/// <summary>Günlük ciro serisinden ML.NET regresyonu ile ertesi gün tahmini üretir.</summary>
public class SalesForecastService : ISalesForecastService
{
    private readonly AktarDbContext _db;

    public SalesForecastService(AktarDbContext db) => _db = db;

    public async Task<SalesForecast> ForecastNextDayAsync(CancellationToken cancellationToken = default)
    {
        var from = DateTime.Today.AddDays(-30);

        var sales = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Items)
            .Where(s => s.Status == SaleStatus.Completed && s.SoldAt >= from)
            .ToListAsync(cancellationToken);

        var dailyRevenue = sales
            .GroupBy(s => s.SoldAt.Date)
            .ToDictionary(g => g.Key, g => g.Sum(s => s.Total));

        if (dailyRevenue.Count < 7)
        {
            return new SalesForecast(
                DateTime.Today.AddDays(1),
                0,
                false,
                $"Tahmin için en az 7 günlük satış gerekir. Şu an {dailyRevenue.Count} günlük veri var.");
        }

        var firstDay = dailyRevenue.Keys.Min();
        var lastDay = dailyRevenue.Keys.Max();
        var forecastDay = lastDay.AddDays(1);
        var spanDays = Math.Max(1d, (lastDay - firstDay).TotalDays);
        var revenueScale = Math.Max(1m, dailyRevenue.Values.Max());

        // Gün indeksini [0,1] aralığına, ciroyu da aynı ölçeğe çekip SDCA'yı kararlı hale getiriyoruz.
        var rows = new List<ForecastInput>();
        for (var date = firstDay; date <= lastDay; date = date.AddDays(1))
        {
            rows.Add(new ForecastInput
            {
                DayIndex = (float)((date - firstDay).TotalDays / spanDays),
                Revenue = (float)(dailyRevenue.GetValueOrDefault(date, 0m) / revenueScale)
            });
        }

        var mlContext = new MLContext(seed: 42);
        var data = mlContext.Data.LoadFromEnumerable(rows);

        var pipeline = mlContext.Transforms
            .Concatenate("Features", nameof(ForecastInput.DayIndex))
            .Append(mlContext.Regression.Trainers.OnlineGradientDescent(
                labelColumnName: nameof(ForecastInput.Revenue),
                numberOfIterations: 5000));

        var model = pipeline.Fit(data);
        var engine = mlContext.Model.CreatePredictionEngine<ForecastInput, ForecastOutput>(model);
        var prediction = engine.Predict(new ForecastInput
        {
            DayIndex = (float)((forecastDay - firstDay).TotalDays / spanDays)
        });

        var value = Math.Max(0m, (decimal)prediction.Revenue * revenueScale);

        return new SalesForecast(
            forecastDay,
            Numbers.RoundMoney(value),
            true,
            $"{dailyRevenue.Count} günlük satıştan ML.NET regresyonu ile tahmin edildi.");
    }

    private sealed class ForecastInput
    {
        public float DayIndex { get; set; }
        public float Revenue { get; set; }
    }

    private sealed class ForecastOutput
    {
        [ColumnName("Score")]
        public float Revenue { get; set; }
    }
}
