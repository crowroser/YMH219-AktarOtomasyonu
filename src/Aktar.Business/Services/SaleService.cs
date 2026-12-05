using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class SaleService : ISaleService
{
    private readonly IRepository<Sale> _sales;
    private readonly IRepository<Employee> _employees;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<Product> _products;
    private readonly IRepository<RecipeItem> _recipes;
    private readonly IRepository<StockMovement> _movements;
    private readonly IRepository<Payment> _payments;
    private readonly IUnitOfWork _unitOfWork;

    public SaleService(
        IRepository<Sale> sales,
        IRepository<Employee> employees,
        IRepository<Customer> customers,
        IRepository<Product> products,
        IRepository<RecipeItem> recipes,
        IRepository<StockMovement> movements,
        IRepository<Payment> payments,
        IUnitOfWork unitOfWork)
    {
        _sales = sales;
        _employees = employees;
        _customers = customers;
        _products = products;
        _recipes = recipes;
        _movements = movements;
        _payments = payments;
        _unitOfWork = unitOfWork;
    }

    public async Task<Sale> CreateSaleAsync(
        int employeeId,
        int? customerId,
        IReadOnlyList<SaleLineRequest> lines,
        decimal discountAmount,
        string? note = null,
        CancellationToken cancellationToken = default)
    {
        if (lines is null || lines.Count == 0)
            throw new ValidationException("Satış için en az bir ürün eklenmelidir.");

        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken)
                       ?? throw new NotFoundException("Satışı yapan personel bulunamadı.");
        if (!employee.IsActive)
            throw new ValidationException("Pasif personel satış yapamaz.");

        Customer? customer = null;
        if (customerId.HasValue)
        {
            customer = await _customers.GetByIdAsync(customerId.Value, cancellationToken)
                       ?? throw new NotFoundException("Müşteri bulunamadı.");
            if (!customer.IsActive)
                throw new ValidationException("Pasif müşteriye satış yapılamaz.");
        }

        var sale = new Sale(employee, customer, note);

        foreach (var line in lines)
        {
            if (line.Quantity <= 0)
                throw new ValidationException("Satır miktarı sıfırdan büyük olmalıdır.");

            var product = await _products.GetByIdAsync(line.ProductId, cancellationToken)
                          ?? throw new NotFoundException("Satışa eklenen ürün bulunamadı.");
            if (!product.IsActive)
                throw new ValidationException($"'{product.Name}' pasif durumda, satılamaz.");

            await EnsureStockAsync(product, line.Quantity, cancellationToken);
            sale.AddItem(product, line.Quantity);
        }

        sale.ApplyDiscount(discountAmount);

        await _sales.AddAsync(sale, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return sale;
    }

    public async Task<Sale> CompleteSaleAsync(int saleId, PaymentMethod method, CancellationToken cancellationToken = default)
    {
        var sale = await _sales.Query()
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.Customer)
            .FirstOrDefaultAsync(s => s.Id == saleId, cancellationToken)
            ?? throw new NotFoundException("Satış bulunamadı.");

        if (sale.Status != SaleStatus.Open)
            throw new ValidationException("Bu satış zaten kapatılmış.");

        foreach (var item in sale.Items)
        {
            if (item.Product.Kind == ProductKind.Mixture)
            {
                await ConsumeMixtureAsync(item, cancellationToken);
            }
            else
            {
                item.Product.AdjustStock(-item.Quantity);
                await _movements.AddAsync(
                    new StockMovement(item.Product, -item.Quantity, StockMovementReason.Sale, $"Satış #{sale.Id}"),
                    cancellationToken);
            }
        }

        var payment = new Payment(sale, method, sale.Total);
        await _payments.AddAsync(payment, cancellationToken);

        sale.Complete();
        sale.Customer?.AddPoints(sale.Total);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return sale;
    }

    public Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _sales.Query()
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.Customer)
            .Include(s => s.Employee)
            .Include(s => s.Payment)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<List<Sale>> GetRecentAsync(int take = 100, CancellationToken cancellationToken = default) =>
        _sales.Query()
            .AsNoTracking()
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.Customer)
            .Include(s => s.Employee)
            .Include(s => s.Payment)
            .OrderByDescending(s => s.SoldAt)
            .Take(take)
            .ToListAsync(cancellationToken);

    private async Task EnsureStockAsync(Product product, decimal quantity, CancellationToken cancellationToken)
    {
        if (product.Kind != ProductKind.Mixture)
        {
            if (product.StockQuantity < quantity)
                throw new InsufficientStockException(
                    $"'{product.Name}' için yeterli stok yok. Mevcut: {product.StockQuantity:0.###} {product.UnitLabel}.");
            return;
        }

        var recipe = await GetRecipeAsync(product.Id, cancellationToken);
        if (recipe.Count == 0)
            throw new ValidationException($"'{product.Name}' karışımının reçetesi tanımlı değil.");

        var total = recipe.Sum(r => r.Quantity);
        foreach (var item in recipe)
        {
            var required = item.Quantity / total * quantity;
            if (item.IngredientProduct.StockQuantity < required)
                throw new InsufficientStockException(
                    $"'{product.Name}' karışımı için '{item.IngredientProduct.Name}' stoğu yetersiz. " +
                    $"Gerekli: {required:0.###} {item.IngredientProduct.UnitLabel}.");
        }
    }

    private async Task ConsumeMixtureAsync(SaleItem item, CancellationToken cancellationToken)
    {
        var recipe = await GetRecipeAsync(item.ProductId, cancellationToken);
        if (recipe.Count == 0)
            throw new ValidationException($"'{item.Product.Name}' karışımının reçetesi tanımlı değil.");

        var total = recipe.Sum(r => r.Quantity);
        foreach (var ingredient in recipe)
        {
            var required = Numbers.RoundQuantity(ingredient.Quantity / total * item.Quantity);
            ingredient.IngredientProduct.AdjustStock(-required);
            await _movements.AddAsync(
                new StockMovement(
                    ingredient.IngredientProduct,
                    -required,
                    StockMovementReason.Sale,
                    $"Satış #{item.SaleId} - {item.Product.Name} karışımı"),
                cancellationToken);
        }
    }

    private Task<List<RecipeItem>> GetRecipeAsync(int mixtureProductId, CancellationToken cancellationToken) =>
        _recipes.Query()
            .Include(r => r.IngredientProduct)
            .Where(r => r.MixtureProductId == mixtureProductId)
            .ToListAsync(cancellationToken);
}
