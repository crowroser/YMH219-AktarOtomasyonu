using Aktar.Core.Common;

namespace Aktar.Core.Entities;

/// <summary>Ürün kategorisi (baharat, bitki çayı, yağ...).</summary>
public class Category : BaseEntity
{
    private readonly List<Product> _products = new();

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;
    public IReadOnlyCollection<Product> Products => _products;

    protected Category() { }

    public Category(string name, string? description = null)
    {
        SetName(name);
        ChangeDescription(description);
    }

    public void Update(string name, string? description)
    {
        SetName(name);
        ChangeDescription(description);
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
            throw new ValidationException("Kategori adı boş olamaz.");
        Name = name.Trim();
    }

    private void ChangeDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
