using Aktar.Core.Enums;

namespace Aktar.Core.Dtos;

public record CategoryInput(string Name, string? Description);

public record SupplierInput(string Name, string? Phone, string? Email, string? Address, string? TaxNumber);

public record ProductInput(
    string Name,
    int CategoryId,
    ProductKind Kind,
    SaleUnit SaleUnit,
    decimal UnitPrice,
    decimal MinStockLevel,
    int? SupplierId,
    DateTime? ExpiryDate,
    string? Description,
    decimal InitialStock = 0);

public record CustomerInput(string FullName, string? Phone, string? Email);

public record SaleLineRequest(int ProductId, decimal Quantity);

public record RecipeLineRequest(int IngredientProductId, decimal Quantity);

public record TopProductRow(int ProductId, string ProductName, decimal Quantity, decimal Revenue);

public record DailySalesPoint(DateTime Date, decimal Revenue);

public record DashboardSummary(
    decimal TodayRevenue,
    int TodaySaleCount,
    int LowStockCount,
    int ActiveProductCount,
    IReadOnlyList<TopProductRow> TopProducts,
    IReadOnlyList<DailySalesPoint> Last7Days);

public record ProductRecommendation(int ProductId, string ProductName, double Score, string Reason);

public record SalesForecast(DateTime ForDate, decimal PredictedRevenue, bool HasEnoughData, string Message);

public record AiAnswer(bool Success, string Text, string? Error = null);

public record DailySalesReportRow(DateTime Date, int SaleCount, decimal Revenue);

public record TopProductReportRow(int ProductId, string ProductName, decimal Quantity, decimal Revenue);
