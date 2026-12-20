using Aktar.Business.Services;
using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Tests;

public class ServiceTests
{
    [Fact]
    public async Task AuthService_LogsIn_WithCorrectPassword_AndRejectsWrong()
    {
        await using var db = new TestDatabase();
        var (_, employee, _) = await db.SeedBasicAsync();
        var service = new AuthService(db.Repository<Employee>());

        var result = await service.LoginAsync("TEST", "1234");
        Assert.Equal(employee.Id, result.Id);

        await Assert.ThrowsAsync<AuthenticationException>(
            () => service.LoginAsync("test", "yanlis"));
    }

    [Fact]
    public async Task SaleService_Complete_DecreasesStock_AndAddsPayment()
    {
        await using var db = new TestDatabase();
        var (_, employee, product) = await db.SeedBasicAsync(stock: 500, unitPrice: 2m);

        var service = new SaleService(
            db.Repository<Sale>(),
            db.Repository<Employee>(),
            db.Repository<Customer>(),
            db.Repository<Product>(),
            db.Repository<RecipeItem>(),
            db.Repository<StockMovement>(),
            db.Repository<Payment>(),
            db.UnitOfWork);

        var sale = await service.CreateSaleAsync(
            employee.Id,
            null,
            new[] { new SaleLineRequest(product.Id, 100) },
            discountAmount: 10m);

        Assert.Equal(190m, sale.Total);

        await service.CompleteSaleAsync(sale.Id, PaymentMethod.Cash);

        var reloaded = await db.Context.Products.AsNoTracking().SingleAsync(p => p.Id == product.Id);
        Assert.Equal(400m, reloaded.StockQuantity);

        var payment = await db.Context.Payments.AsNoTracking().SingleAsync();
        Assert.Equal(PaymentMethod.Cash, payment.Method);
        Assert.Equal(190m, payment.Amount);

        await Assert.ThrowsAsync<ValidationException>(
            () => service.CompleteSaleAsync(sale.Id, PaymentMethod.Cash));
    }

    [Fact]
    public async Task SaleService_RejectsSale_WhenStockInsufficient()
    {
        await using var db = new TestDatabase();
        var (_, employee, product) = await db.SeedBasicAsync(stock: 50);

        var service = new SaleService(
            db.Repository<Sale>(),
            db.Repository<Employee>(),
            db.Repository<Customer>(),
            db.Repository<Product>(),
            db.Repository<RecipeItem>(),
            db.Repository<StockMovement>(),
            db.Repository<Payment>(),
            db.UnitOfWork);

        await Assert.ThrowsAsync<InsufficientStockException>(() => service.CreateSaleAsync(
            employee.Id,
            null,
            new[] { new SaleLineRequest(product.Id, 100) },
            discountAmount: 0));
    }

    [Fact]
    public async Task MixtureService_SetRecipe_AppliesMarkup_AndUpdatesPrice()
    {
        await using var db = new TestDatabase();
        var category = new Category("Karışım");
        db.Context.Categories.Add(category);
        await db.Context.SaveChangesAsync();

        var first = new Product("Birinci", category.Id, SaleUnit.Gram, 1m, 1000, 100);
        var second = new Product("İkinci", category.Id, SaleUnit.Gram, 2m, 1000, 100);
        var mixture = new Product("Karışım", category.Id, SaleUnit.Gram, 1m, 0, 0, ProductKind.Mixture);
        db.Context.Products.AddRange(first, second, mixture);
        await db.Context.SaveChangesAsync();

        var service = new MixtureService(
            db.Repository<Product>(),
            db.Repository<RecipeItem>(),
            db.UnitOfWork);

        await service.SetRecipeAsync(mixture.Id, new[]
        {
            new RecipeLineRequest(first.Id, 400),
            new RecipeLineRequest(second.Id, 300)
        });

        // (400*1 + 300*2) / 700 * 1.25 = 1.7857 -> 1.79
        var reloaded = await db.Context.Products.AsNoTracking().SingleAsync(p => p.Id == mixture.Id);
        Assert.Equal(1.79m, reloaded.UnitPrice);

        var price = await service.CalculatePriceAsync(mixture.Id);
        Assert.Equal(1.79m, price);
    }

    [Fact]
    public async Task MixtureService_RejectsDuplicateIngredient()
    {
        await using var db = new TestDatabase();
        var category = new Category("Karışım");
        db.Context.Categories.Add(category);
        await db.Context.SaveChangesAsync();

        var ingredient = new Product("Birinci", category.Id, SaleUnit.Gram, 1m, 1000, 100);
        var mixture = new Product("Karışım", category.Id, SaleUnit.Gram, 1m, 0, 0, ProductKind.Mixture);
        db.Context.Products.AddRange(ingredient, mixture);
        await db.Context.SaveChangesAsync();

        var service = new MixtureService(
            db.Repository<Product>(),
            db.Repository<RecipeItem>(),
            db.UnitOfWork);

        await Assert.ThrowsAsync<ValidationException>(() => service.SetRecipeAsync(mixture.Id, new[]
        {
            new RecipeLineRequest(ingredient.Id, 100),
            new RecipeLineRequest(ingredient.Id, 200)
        }));
    }

    [Fact]
    public async Task CategoryService_RejectsDuplicateNames()
    {
        await using var db = new TestDatabase();
        var service = new CategoryService(db.Repository<Category>(), db.UnitOfWork);

        await service.CreateAsync(new CategoryInput("Baharat", "ilk"));

        await Assert.ThrowsAsync<ValidationException>(
            () => service.CreateAsync(new CategoryInput("Baharat", "ikinci")));
    }

    [Fact]
    public async Task DashboardService_ReportsTodayRevenue()
    {
        await using var db = new TestDatabase();
        var (_, employee, product) = await db.SeedBasicAsync(stock: 1000, unitPrice: 5m);

        var sale = new Sale(employee);
        sale.AddItem(product, 20);
        sale.Complete();
        db.Context.Sales.Add(sale);
        await db.Context.SaveChangesAsync();

        var service = new DashboardService(db.Context);
        var summary = await service.GetSummaryAsync();

        Assert.Equal(100m, summary.TodayRevenue);
        Assert.Equal(1, summary.TodaySaleCount);
        Assert.Contains(summary.TopProducts, p => p.ProductId == product.Id && p.Revenue == 100m);
    }

    [Fact]
    public async Task SalesForecast_TrainedOnTrend_ReturnsReasonableNextDay()
    {
        await using var db = new TestDatabase();
        var (_, employee, product) = await db.SeedBasicAsync(stock: 100_000, unitPrice: 1m);

        var today = DateTime.Today;
        for (var i = 0; i < 10; i++)
        {
            var sale = new Sale(employee, soldAt: today.AddDays(-9 + i));
            sale.AddItem(product, 1000 + (i * 100)); // 1.000 → 1.900 TL artan seri
            sale.Complete();
            db.Context.Sales.Add(sale);
        }
        await db.Context.SaveChangesAsync();

        var service = new SalesForecastService(db.Context);
        var forecast = await service.ForecastNextDayAsync();

        Assert.True(forecast.HasEnoughData);
        Assert.Equal(today.AddDays(1), forecast.ForDate);
        Assert.InRange(forecast.PredictedRevenue, 1850m, 2050m);
    }
}
