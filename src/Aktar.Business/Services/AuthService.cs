using Aktar.Core.Common;
using Aktar.Core.Entities;
using Aktar.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<Employee> _employees;

    public AuthService(IRepository<Employee> employees) => _employees = employees;

    public async Task<Employee> LoginAsync(string userName, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            throw new ValidationException("Kullanıcı adı ve parola zorunludur.");

        var normalized = userName.Trim().ToLowerInvariant();
        var employee = await _employees.Query()
            .FirstOrDefaultAsync(e => e.UserName == normalized, cancellationToken);

        if (employee is null || !employee.IsActive || !employee.VerifyPassword(password))
            throw new AuthenticationException("Kullanıcı adı veya parola hatalı.");

        return employee;
    }
}
