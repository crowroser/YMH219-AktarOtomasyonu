using Aktar.Core.Common;

namespace Aktar.Core.Entities;

/// <summary>Ürünü tedarik eden işletme.</summary>
public class Supplier : BaseEntity
{
    private readonly List<Product> _products = new();

    public string Name { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public string? Address { get; private set; }
    public string? TaxNumber { get; private set; }
    public bool IsActive { get; private set; } = true;
    public IReadOnlyCollection<Product> Products => _products;

    protected Supplier() { }

    public Supplier(string name, string? phone = null, string? email = null, string? address = null, string? taxNumber = null)
    {
        SetName(name);
        UpdateContact(phone, email, address, taxNumber);
    }

    public void Update(string name, string? phone, string? email, string? address, string? taxNumber)
    {
        SetName(name);
        UpdateContact(phone, email, address, taxNumber);
        Touch();
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        Touch();
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Tedarikçi adı boş olamaz.");
        Name = name.Trim();
    }

    private void UpdateContact(string? phone, string? email, string? address, string? taxNumber)
    {
        if (!string.IsNullOrWhiteSpace(email) && !email.Contains('@'))
            throw new ValidationException("Tedarikçi e-posta adresi geçerli değil.");

        Phone = Normalize(phone);
        Email = Normalize(email);
        Address = Normalize(address);
        TaxNumber = Normalize(taxNumber);
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
