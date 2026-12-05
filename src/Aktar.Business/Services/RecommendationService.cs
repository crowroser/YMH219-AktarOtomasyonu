using Aktar.Core.Dtos;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Data;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

/// <summary>
/// Market-basket (birlikte satın alınma) analizi.
/// Geçmiş satışlarda aynı fişte geçen ürünleri sayarak öneri üretir.
/// </summary>
public class RecommendationService : IRecommendationService
{
    private readonly AktarDbContext _db;
    private List<Core.Entities.Sale>? _cache;
    private DateTime _cacheDate;

    public RecommendationService(AktarDbContext db) => _db = db;

    public async Task<List<ProductRecommendation>> GetForProductAsync(int productId, int take = 5, CancellationToken cancellationToken = default)
    {
        var sales = await LoadRecentSalesAsync(cancellationToken);
        var relevant = sales.Where(s => s.Items.Any(i => i.ProductId == productId)).ToList();

        var result = relevant
            .SelectMany(s => s.Items)
            .Where(i => i.ProductId != productId)
            .GroupBy(i => new { i.ProductId, i.Product.Name })
            .Select(g => new ProductRecommendation(
                g.Key.ProductId,
                g.Key.Name,
                g.Count(),
                "Birlikte satın alınma"))
            .OrderByDescending(r => r.Score)
            .ThenBy(r => r.ProductName)
            .Take(take)
            .ToList();

        return result.Count > 0 ? result : BuildTopSellers(sales, take);
    }

    public async Task<List<ProductRecommendation>> GetForCustomerAsync(int customerId, int take = 5, CancellationToken cancellationToken = default)
    {
        var sales = await LoadRecentSalesAsync(cancellationToken);
        var customerSales = sales.Where(s => s.CustomerId == customerId).ToList();

        var purchased = customerSales
            .SelectMany(s => s.Items)
            .Select(i => i.ProductId)
            .Distinct()
            .ToHashSet();

        var result = customerSales
            .SelectMany(s => s.Items)
            .Where(i => !purchased.Contains(i.ProductId))
            .GroupBy(i => new { i.ProductId, i.Product.Name })
            .Select(g => new ProductRecommendation(
                g.Key.ProductId,
                g.Key.Name,
                g.Count(),
                "Müşterinin geçmiş sepetleri"))
            .OrderByDescending(r => r.Score)
            .ThenBy(r => r.ProductName)
            .Take(take)
            .ToList();

        return result.Count > 0 ? result : BuildTopSellers(sales, take);
    }

    private async Task<List<Core.Entities.Sale>> LoadRecentSalesAsync(CancellationToken cancellationToken)
    {
        if (_cache is not null && _cacheDate == DateTime.Today)
            return _cache;

        var from = DateTime.Today.AddDays(-90);
        _cache = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Where(s => s.Status == SaleStatus.Completed && s.SoldAt >= from)
            .ToListAsync(cancellationToken);
        _cacheDate = DateTime.Today;
        return _cache;
    }

    private static List<ProductRecommendation> BuildTopSellers(IEnumerable<Core.Entities.Sale> sales, int take) =>
        sales
            .SelectMany(s => s.Items)
            .GroupBy(i => new { i.ProductId, i.Product.Name })
            .Select(g => new ProductRecommendation(
                g.Key.ProductId,
                g.Key.Name,
                g.Sum(i => (double)i.Quantity),
                "En çok satanlar"))
            .OrderByDescending(r => r.Score)
            .Take(take)
            .ToList();
}
