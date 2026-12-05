using Aktar.Core.Common;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class StockService : IStockService
{
    private readonly IRepository<Product> _products;
    private readonly IRepository<StockMovement> _movements;
    private readonly IUnitOfWork _unitOfWork;

    public StockService(
        IRepository<Product> products,
        IRepository<StockMovement> movements,
        IUnitOfWork unitOfWork)
    {
        _products = products;
        _movements = movements;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockMovement> AddStockAsync(int productId, decimal quantity, string? note = null, CancellationToken cancellationToken = default)
    {
        if (quantity <= 0)
            throw new ValidationException("Eklenecek stok miktarı sıfırdan büyük olmalıdır.");

        var product = await _products.GetByIdAsync(productId, cancellationToken)
                      ?? throw new NotFoundException("Ürün bulunamadı.");

        product.AdjustStock(quantity);
        var movement = new StockMovement(product, quantity, StockMovementReason.Purchase, note);
        await _movements.AddAsync(movement, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return movement;
    }

    public async Task<StockMovement> RemoveStockAsync(int productId, decimal quantity, StockMovementReason reason, string? note = null, CancellationToken cancellationToken = default)
    {
        if (quantity <= 0)
            throw new ValidationException("Düşülecek stok miktarı sıfırdan büyük olmalıdır.");

        var product = await _products.GetByIdAsync(productId, cancellationToken)
                      ?? throw new NotFoundException("Ürün bulunamadı.");

        product.AdjustStock(-quantity);
        var movement = new StockMovement(product, -quantity, reason, note);
        await _movements.AddAsync(movement, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return movement;
    }

    public Task<List<StockMovement>> GetRecentAsync(int take = 100, CancellationToken cancellationToken = default) =>
        _movements.Query()
            .AsNoTracking()
            .Include(m => m.Product)
            .OrderByDescending(m => m.MovedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
}
