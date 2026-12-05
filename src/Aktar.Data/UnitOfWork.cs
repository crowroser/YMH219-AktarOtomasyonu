using Aktar.Core.Interfaces;

namespace Aktar.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AktarDbContext _context;

    public UnitOfWork(AktarDbContext context) => _context = context;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
