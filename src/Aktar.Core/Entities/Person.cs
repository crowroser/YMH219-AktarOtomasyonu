using Aktar.Core.Common;

namespace Aktar.Core.Entities;

/// <summary>Müşteri ve personelin ortak kişi bilgileri.</summary>
public abstract class Person : BaseEntity
{
    public string FullName { get; protected set; } = string.Empty;
    public string? Phone { get; protected set; }
    public string? Email { get; protected set; }
    public bool IsActive { get; protected set; } = true;

    protected Person() { }

    protected Person(string fullName, string? phone = null, string? email = null)
    {
        SetFullName(fullName);
        SetContact(phone, email);
    }

    protected void SetFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ValidationException("Ad soyad boş olamaz.");
        FullName = fullName.Trim();
    }

    protected void SetContact(string? phone, string? email)
    {
        if (!string.IsNullOrWhiteSpace(email) && !email.Contains('@'))
            throw new ValidationException("E-posta adresi geçerli değil.");

        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        Touch();
    }
}
