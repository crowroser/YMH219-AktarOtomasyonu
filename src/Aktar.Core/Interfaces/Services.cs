using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Enums;

namespace Aktar.Core.Interfaces;

public interface IAuthService
{
    Task<Employee> LoginAsync(string userName, string password, CancellationToken cancellationToken = default);
}

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<Category> CreateAsync(CategoryInput input, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, CategoryInput input, CancellationToken cancellationToken = default);
    Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}

public interface ISupplierService
{
    Task<List<Supplier>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<Supplier> CreateAsync(SupplierInput input, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, SupplierInput input, CancellationToken cancellationToken = default);
    Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}

public interface IProductService
{
    Task<List<Product>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Product>> GetLowStockAsync(CancellationToken cancellationToken = default);
    Task<Product> CreateAsync(ProductInput input, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, ProductInput input, CancellationToken cancellationToken = default);
    Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<Customer> CreateAsync(CustomerInput input, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, CustomerInput input, CancellationToken cancellationToken = default);
    Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}

public interface IStockService
{
    Task<StockMovement> AddStockAsync(int productId, decimal quantity, string? note = null, CancellationToken cancellationToken = default);
    Task<StockMovement> RemoveStockAsync(int productId, decimal quantity, StockMovementReason reason, string? note = null, CancellationToken cancellationToken = default);
    Task<List<StockMovement>> GetRecentAsync(int take = 100, CancellationToken cancellationToken = default);
}

public interface ISaleService
{
    Task<Sale> CreateSaleAsync(int employeeId, int? customerId, IReadOnlyList<SaleLineRequest> lines, decimal discountAmount, string? note = null, CancellationToken cancellationToken = default);
    Task<Sale> CompleteSaleAsync(int saleId, PaymentMethod method, CancellationToken cancellationToken = default);
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Sale>> GetRecentAsync(int take = 100, CancellationToken cancellationToken = default);
}

public interface IMixtureService
{
    Task<List<RecipeItem>> GetRecipeAsync(int mixtureProductId, CancellationToken cancellationToken = default);
    Task<decimal> CalculatePriceAsync(int mixtureProductId, CancellationToken cancellationToken = default);
    Task SetRecipeAsync(int mixtureProductId, IReadOnlyList<RecipeLineRequest> lines, CancellationToken cancellationToken = default);
}

public interface IRecommendationService
{
    Task<List<ProductRecommendation>> GetForProductAsync(int productId, int take = 5, CancellationToken cancellationToken = default);
    Task<List<ProductRecommendation>> GetForCustomerAsync(int customerId, int take = 5, CancellationToken cancellationToken = default);
}

public interface ISalesForecastService
{
    Task<SalesForecast> ForecastNextDayAsync(CancellationToken cancellationToken = default);
}

public interface IAiAdvisor
{
    bool IsConfigured { get; }
    Task<AiAnswer> AskAsync(string question, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default);
}

public interface IReportService
{
    Task<List<DailySalesReportRow>> GetDailySalesAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<List<TopProductReportRow>> GetTopProductsAsync(DateTime from, DateTime to, int take = 10, CancellationToken cancellationToken = default);
}
