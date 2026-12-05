using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class ProductService : IProductService
{
    private readonly IRepository<Product> _products;
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Supplier> _suppliers;
    private readonly IRepository<StockMovement> _stockMovements;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(
        IRepository<Product> products,
        IRepository<Category> categories,
        IRepository<Supplier> suppliers,
        IRepository<StockMovement> stockMovements,
        IUnitOfWork unitOfWork)
    {
        _products = products;
        _categories = categories;
        _suppliers = suppliers;
        _stockMovements = stockMovements;
        _unitOfWork = unitOfWork;
    }

    public Task<List<Product>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default) =>
        _products.Query()
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Where(p => includeInactive || p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _products.Query()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<List<Product>> GetLowStockAsync(CancellationToken cancellationToken = default) =>
        _products.Query()
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.StockQuantity <= p.MinStockLevel)
            .OrderBy(p => p.StockQuantity)
            .ToListAsync(cancellationToken);

    public async Task<Product> CreateAsync(ProductInput input, CancellationToken cancellationToken = default)
    {
        await EnsureReferencesAsync(input, cancellationToken);

        var product = new Product(
            input.Name,
            input.CategoryId,
            input.SaleUnit,
            input.UnitPrice,
            input.InitialStock,
            input.MinStockLevel,
            input.Kind,
            input.SupplierId,
            input.ExpiryDate,
            input.Description);

        await _products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (input.InitialStock > 0)
        {
            await _stockMovements.AddAsync(
                new StockMovement(product, input.InitialStock, StockMovementReason.Purchase, "Açılış stoğu"),
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return product;
    }

    public async Task UpdateAsync(int id, ProductInput input, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken)
                       ?? throw new NotFoundException("Ürün bulunamadı.");

        await EnsureReferencesAsync(input, cancellationToken);

        product.Update(
            input.Name,
            input.CategoryId,
            input.Kind,
            input.SaleUnit,
            input.UnitPrice,
            input.MinStockLevel,
            input.SupplierId,
            input.ExpiryDate,
            input.Description);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken)
                       ?? throw new NotFoundException("Ürün bulunamadı.");
        product.SetActive(isActive);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureReferencesAsync(ProductInput input, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            throw new ValidationException("Ürün adı boş olamaz.");

        var categoryExists = await _categories.Query().AnyAsync(c => c.Id == input.CategoryId && c.IsActive, cancellationToken);
        if (!categoryExists)
            throw new ValidationException("Seçilen kategori bulunamadı veya pasif.");

        if (input.SupplierId.HasValue)
        {
            var supplierExists = await _suppliers.Query().AnyAsync(s => s.Id == input.SupplierId.Value, cancellationToken);
            if (!supplierExists)
                throw new ValidationException("Seçilen tedarikçi bulunamadı.");
        }
    }
}
