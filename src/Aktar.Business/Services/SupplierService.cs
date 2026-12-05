using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class SupplierService : ISupplierService
{
    private readonly IRepository<Supplier> _suppliers;
    private readonly IUnitOfWork _unitOfWork;

    public SupplierService(IRepository<Supplier> suppliers, IUnitOfWork unitOfWork)
    {
        _suppliers = suppliers;
        _unitOfWork = unitOfWork;
    }

    public Task<List<Supplier>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default) =>
        _suppliers.Query()
            .AsNoTracking()
            .Where(s => includeInactive || s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);

    public async Task<Supplier> CreateAsync(SupplierInput input, CancellationToken cancellationToken = default)
    {
        await EnsureNameAvailableAsync(input.Name, null, cancellationToken);

        var supplier = new Supplier(input.Name, input.Phone, input.Email, input.Address, input.TaxNumber);
        await _suppliers.AddAsync(supplier, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return supplier;
    }

    public async Task UpdateAsync(int id, SupplierInput input, CancellationToken cancellationToken = default)
    {
        var supplier = await _suppliers.GetByIdAsync(id, cancellationToken)
                       ?? throw new NotFoundException("Tedarikçi bulunamadı.");

        await EnsureNameAvailableAsync(input.Name, id, cancellationToken);
        supplier.Update(input.Name, input.Phone, input.Email, input.Address, input.TaxNumber);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var supplier = await _suppliers.GetByIdAsync(id, cancellationToken)
                       ?? throw new NotFoundException("Tedarikçi bulunamadı.");
        supplier.SetActive(isActive);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureNameAvailableAsync(string name, int? excludingId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Tedarikçi adı boş olamaz.");

        var trimmed = name.Trim();
        var exists = await _suppliers.Query()
            .AnyAsync(s => s.Name == trimmed && s.Id != excludingId, cancellationToken);

        if (exists)
            throw new ValidationException($"'{trimmed}' adlı tedarikçi zaten var.");
    }
}
