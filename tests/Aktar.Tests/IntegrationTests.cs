using Aktar.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Tests;

public class IntegrationTests
{
    [Fact]
    public async Task DatabaseInitializer_CreatesSchema_AndSeedsSampleData()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AktarDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AktarDbContext(options);
        await DatabaseInitializer.InitializeAsync(db);

        Assert.True(await db.Categories.CountAsync() >= 5);
        Assert.True(await db.Suppliers.CountAsync() >= 3);
        Assert.True(await db.Products.CountAsync() >= 20);
        Assert.True(await db.Customers.CountAsync() >= 5);
        Assert.True(await db.Employees.CountAsync() >= 2);
        Assert.True(await db.Sales.CountAsync() > 100);
        Assert.True(await db.RecipeItems.CountAsync() >= 4);

        // Seeder tekrar çalıştırıldığında veriyi çoğaltmamalı.
        var categoryCount = await db.Categories.CountAsync();
        await DatabaseInitializer.InitializeAsync(db);
        Assert.Equal(categoryCount, await db.Categories.CountAsync());
    }

    [Fact]
    public async Task SeededAdmin_CanLogIn()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AktarDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AktarDbContext(options);
        await DatabaseInitializer.InitializeAsync(db);

        var service = new Business.Services.AuthService(new Repository<Core.Entities.Employee>(db));
        var admin = await service.LoginAsync("admin", "1234");

        Assert.Equal(Core.Enums.UserRole.Admin, admin.Role);
    }
}
