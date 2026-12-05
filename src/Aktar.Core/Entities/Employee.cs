using Aktar.Core.Common;
using Aktar.Core.Enums;

namespace Aktar.Core.Entities;

/// <summary>Uygulamaya giriş yapan personel.</summary>
public class Employee : Person
{
    private readonly List<Sale> _sales = new();

    public string UserName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Salt { get; private set; } = string.Empty;
    public UserRole Role { get; private set; } = UserRole.Cashier;
    public IReadOnlyCollection<Sale> Sales => _sales;

    protected Employee() { }

    public Employee(string fullName, string userName, string password, UserRole role = UserRole.Cashier)
        : base(fullName)
    {
        SetUserName(userName);
        SetPassword(password);
        Role = role;
    }

    public void Update(string fullName, string userName, UserRole role)
    {
        SetFullName(fullName);
        SetUserName(userName);
        Role = role;
        Touch();
    }

    public void SetUserName(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new ValidationException("Kullanıcı adı boş olamaz.");
        if (userName.Trim().Length < 3)
            throw new ValidationException("Kullanıcı adı en az 3 karakter olmalıdır.");
        UserName = userName.Trim().ToLowerInvariant();
    }

    public void SetPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            throw new ValidationException("Parola en az 4 karakter olmalıdır.");

        var (hash, salt) = PasswordHasher.Hash(password);
        PasswordHash = hash;
        Salt = salt;
        Touch();
    }

    public bool VerifyPassword(string password) => PasswordHasher.Verify(password, PasswordHash, Salt);
}
