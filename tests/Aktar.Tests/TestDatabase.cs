using Aktar.Core.Common;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Tests;

/// <summary>Her test için bellekte izole SQLite veritabanı oluşturur.</summary>
public sealed class TestDatabase : IAsyncDisposable, IDisposable
{
    private readonly SqliteConnection _connection;

    public AktarDbContext Context { get; }
    public IUnitOfWork UnitOfWork { get; }

    public TestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AktarDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AktarDbContext(options);
        Context.Database.EnsureCreated();
        UnitOfWork = new UnitOfWork(Context);
    }

    public Repository<T> Repository<T>() where T : BaseEntity => new(Context);

    public async Task<(Category Category, Employee Employee, Product Product)> SeedBasicAsync(
        decimal stock = 1000,
        decimal unitPrice = 1m)
    {
        var category = new Category("Test Kategorisi");
        var employee = new Employee("Test Personel", "test", "1234", UserRole.Admin);
        Context.AddRange(category, employee);
        await Context.SaveChangesAsync();

        var product = new Product(
            "Test Ürünü",
            category.Id,
            SaleUnit.Gram,
            unitPrice,
            stock,
            100,
            ProductKind.Spice);

        Context.Products.Add(product);
        await Context.SaveChangesAsync();

        return (category, employee, product);
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
