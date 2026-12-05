using Aktar.Core.Common;
using Aktar.Core.Entities;
using Aktar.Core.Enums;

namespace Aktar.Tests;

public class DomainTests
{
    [Fact]
    public void PasswordHasher_HashAndVerify_Works()
    {
        var (hash, salt) = PasswordHasher.Hash("gizli123");

        Assert.NotEqual("gizli123", hash);
        Assert.True(PasswordHasher.Verify("gizli123", hash, salt));
        Assert.False(PasswordHasher.Verify("yanlis", hash, salt));
    }

    [Fact]
    public void Employee_RequiresMinimumPasswordLength()
    {
        Assert.Throws<ValidationException>(() => new Employee("Ali Veli", "ali", "12"));
    }

    [Fact]
    public void Sale_AddItem_MergesSameProduct()
    {
        var employee = new Employee("Test", "test", "1234");
        var product = new Product("Karabiber", 1, SaleUnit.Gram, 2m, 1000, 100);
        var sale = new Sale(employee);

        sale.AddItem(product, 100);
        sale.AddItem(product, 50);

        var item = Assert.Single(sale.Items);
        Assert.Equal(150, item.Quantity);
        Assert.Equal(300m, sale.Total);
    }

    [Fact]
    public void Sale_ApplyDiscount_ComputesTotal()
    {
        var employee = new Employee("Test", "test", "1234");
        var product = new Product("Karabiber", 1, SaleUnit.Gram, 2m, 1000, 100);
        var sale = new Sale(employee);
        sale.AddItem(product, 100);

        sale.ApplyDiscount(25m);

        Assert.Equal(175m, sale.Total);
    }

    [Fact]
    public void Sale_DiscountCannotExceedSubTotal()
    {
        var employee = new Employee("Test", "test", "1234");
        var product = new Product("Karabiber", 1, SaleUnit.Gram, 2m, 1000, 100);
        var sale = new Sale(employee);
        sale.AddItem(product, 100);

        Assert.Throws<ValidationException>(() => sale.ApplyDiscount(500m));
    }

    [Fact]
    public void Product_AdjustStock_PreventsNegative()
    {
        var product = new Product("Kimyon", 1, SaleUnit.Gram, 1m, 100, 20);

        product.AdjustStock(-40);
        Assert.Equal(60, product.StockQuantity);

        Assert.Throws<InsufficientStockException>(() => product.AdjustStock(-100));
    }

    [Fact]
    public void Product_IsLowStock_WhenAtOrBelowMinimum()
    {
        var product = new Product("Kimyon", 1, SaleUnit.Gram, 1m, 100, 100);

        Assert.True(product.IsLowStock);

        product.AdjustStock(1);
        Assert.False(product.IsLowStock);
    }

    [Fact]
    public void Customer_AddPoints_OnePerTenLiras()
    {
        var customer = new Customer("Ayşe Yılmaz");

        customer.AddPoints(95m);
        Assert.Equal(9, customer.LoyaltyPoints);

        customer.RedeemPoints(4);
        Assert.Equal(5, customer.LoyaltyPoints);
    }

    [Fact]
    public void Sale_Complete_RequiresItems()
    {
        var sale = new Sale(new Employee("Test", "test", "1234"));

        Assert.Throws<ValidationException>(() => sale.Complete());
        Assert.Equal(SaleStatus.Open, sale.Status);
    }
}
