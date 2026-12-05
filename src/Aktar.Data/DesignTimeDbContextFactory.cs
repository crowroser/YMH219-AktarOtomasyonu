using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Aktar.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AktarDbContext>
{
    public AktarDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AktarDbContext>()
            .UseSqlite("Data Source=aktar.db")
            .Options;

        return new AktarDbContext(options);
    }
}
