using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Data;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class ReportService : IReportService
{
    private readonly AktarDbContext _db;

    public ReportService(AktarDbContext db) => _db = db;

    public async Task<List<DailySalesReportRow>> GetDailySalesAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var start = from.Date;
        var endExclusive = to.Date.AddDays(1);

        var sales = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Items)
            .Where(s => s.Status == SaleStatus.Completed && s.SoldAt >= start && s.SoldAt < endExclusive)
            .ToListAsync(cancellationToken);

        return sales
            .GroupBy(s => s.SoldAt.Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailySalesReportRow(
                g.Key,
                g.Count(),
                Numbers.RoundMoney(g.Sum(s => s.Total))))
            .ToList();
    }

    public async Task<List<TopProductReportRow>> GetTopProductsAsync(DateTime from, DateTime to, int take = 10, CancellationToken cancellationToken = default)
    {
        var start = from.Date;
        var endExclusive = to.Date.AddDays(1);

        var sales = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Where(s => s.Status == SaleStatus.Completed && s.SoldAt >= start && s.SoldAt < endExclusive)
            .ToListAsync(cancellationToken);

        return sales
            .SelectMany(s => s.Items)
            .GroupBy(i => new { i.ProductId, i.Product.Name })
            .Select(g => new TopProductReportRow(
                g.Key.ProductId,
                g.Key.Name,
                Numbers.RoundQuantity(g.Sum(i => i.Quantity)),
                Numbers.RoundMoney(g.Sum(i => i.LineTotal))))
            .OrderByDescending(r => r.Revenue)
            .Take(take)
            .ToList();
    }
}
