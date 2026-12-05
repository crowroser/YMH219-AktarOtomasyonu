using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class CustomerService : ICustomerService
{
    private readonly IRepository<Customer> _customers;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(IRepository<Customer> customers, IUnitOfWork unitOfWork)
    {
        _customers = customers;
        _unitOfWork = unitOfWork;
    }

    public Task<List<Customer>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default) =>
        _customers.Query()
            .AsNoTracking()
            .Where(c => includeInactive || c.IsActive)
            .OrderBy(c => c.FullName)
            .ToListAsync(cancellationToken);

    public async Task<Customer> CreateAsync(CustomerInput input, CancellationToken cancellationToken = default)
    {
        var customer = new Customer(input.FullName, input.Phone, input.Email);
        await _customers.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return customer;
    }

    public async Task UpdateAsync(int id, CustomerInput input, CancellationToken cancellationToken = default)
    {
        var customer = await _customers.GetByIdAsync(id, cancellationToken)
                       ?? throw new NotFoundException("Müşteri bulunamadı.");
        customer.Update(input.FullName, input.Phone, input.Email);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var customer = await _customers.GetByIdAsync(id, cancellationToken)
                       ?? throw new NotFoundException("Müşteri bulunamadı.");
        customer.SetActive(isActive);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
