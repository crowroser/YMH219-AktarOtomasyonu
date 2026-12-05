using Aktar.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Data;

public static class DatabaseInitializer
{
    /// <summary>Veritabanını oluşturur (varsa migration uygular) ve boşsa örnek veriyi yükler.</summary>
    public static async Task InitializeAsync(AktarDbContext db, CancellationToken cancellationToken = default)
    {
        if (db.Database.GetMigrations().Any())
            await db.Database.MigrateAsync(cancellationToken);
        else
            await db.Database.EnsureCreatedAsync(cancellationToken);

        await DbSeeder.SeedAsync(db, cancellationToken);
    }
}
