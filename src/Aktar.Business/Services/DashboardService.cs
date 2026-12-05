using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Data;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class DashboardService : IDashboardService
{
    private readonly AktarDbContext _db;

    public DashboardService(AktarDbContext db) => _db = db;

    public async Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var from = DateTime.Today.AddDays(-29);

        var sales = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Where(s => s.Status == SaleStatus.Completed && s.SoldAt >= from)
            .ToListAsync(cancellationToken);

        var todaySales = sales.Where(s => s.SoldAt.Date == DateTime.Today).ToList();

        var topProducts = sales
            .SelectMany(s => s.Items)
            .GroupBy(i => new { i.ProductId, i.Product.Name })
            .Select(g => new TopProductRow(
                g.Key.ProductId,
                g.Key.Name,
                Numbers.RoundQuantity(g.Sum(i => i.Quantity)),
                Numbers.RoundMoney(g.Sum(i => i.LineTotal))))
            .OrderByDescending(r => r.Revenue)
            .Take(5)
            .ToList();

        var last7 = Enumerable.Range(0, 7)
            .Select(offset =>
            {
                var date = DateTime.Today.AddDays(-6 + offset);
                var revenue = sales.Where(s => s.SoldAt.Date == date).Sum(s => s.Total);
                return new DailySalesPoint(date, Numbers.RoundMoney(revenue));
            })
            .ToList();

        var lowStockCount = await _db.Products
            .CountAsync(p => p.IsActive && p.StockQuantity <= p.MinStockLevel, cancellationToken);

        var activeProductCount = await _db.Products
            .CountAsync(p => p.IsActive, cancellationToken);

        return new DashboardSummary(
            Numbers.RoundMoney(todaySales.Sum(s => s.Total)),
            todaySales.Count,
            lowStockCount,
            activeProductCount,
            topProducts,
            last7);
    }
}
