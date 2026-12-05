using Aktar.Core.Common;
using Aktar.Core.Enums;

namespace Aktar.Core.Entities;

/// <summary>
/// Satılan ürün. Fiyat her zaman <see cref="SaleUnit"/> başına tek birim fiyatıdır.
/// Stok miktarı da aynı birimde tutulur.
/// </summary>
public class Product : BaseEntity
{
    public int CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    public int? SupplierId { get; private set; }
    public Supplier? Supplier { get; private set; }

    public string Name { get; private set; } = string.Empty;
    public ProductKind Kind { get; private set; } = ProductKind.Other;
    public SaleUnit SaleUnit { get; private set; } = SaleUnit.Gram;
    public decimal UnitPrice { get; private set; }
    public decimal StockQuantity { get; private set; }
    public decimal MinStockLevel { get; private set; }
    public DateTime? ExpiryDate { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? Description { get; private set; }

    public bool IsLowStock => StockQuantity <= MinStockLevel;

    protected Product() { }

    public Product(
        string name,
        int categoryId,
        SaleUnit saleUnit,
        decimal unitPrice,
        decimal stockQuantity,
        decimal minStockLevel,
        ProductKind kind = ProductKind.Other,
        int? supplierId = null,
        DateTime? expiryDate = null,
        string? description = null)
    {
        SetName(name);
        if (categoryId <= 0)
            throw new ValidationException("Ürün için bir kategori seçilmelidir.");

        CategoryId = categoryId;
        Kind = kind;
        SaleUnit = saleUnit;
        ChangePrice(unitPrice);
        SetStock(stockQuantity);
        SetMinStock(minStockLevel);
        SupplierId = supplierId;
        ExpiryDate = expiryDate;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public void Update(
        string name,
        int categoryId,
        ProductKind kind,
        SaleUnit saleUnit,
        decimal unitPrice,
        decimal minStockLevel,
        int? supplierId,
        DateTime? expiryDate,
        string? description)
    {
        SetName(name);
        if (categoryId <= 0)
            throw new ValidationException("Ürün için bir kategori seçilmelidir.");

        CategoryId = categoryId;
        Kind = kind;
        SaleUnit = saleUnit;
        ChangePrice(unitPrice);
        SetMinStock(minStockLevel);
        SupplierId = supplierId;
        ExpiryDate = expiryDate;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Touch();
    }

    /// <summary>Stok miktarını delta kadar değiştirir; sıfırın altına düşüremez.</summary>
    public void AdjustStock(decimal delta)
    {
        if (delta == 0)
            return;

        var next = StockQuantity + delta;
        if (next < 0)
            throw new InsufficientStockException(
                $"'{Name}' için yeterli stok yok. Mevcut: {StockQuantity:0.###} {UnitLabel}, istenen: {Math.Abs(delta):0.###} {UnitLabel}.");

        StockQuantity = Numbers.RoundQuantity(next);
        Touch();
    }

    public void ChangePrice(decimal unitPrice)
    {
        if (unitPrice <= 0)
            throw new ValidationException("Birim fiyat sıfırdan büyük olmalıdır.");
        UnitPrice = Numbers.RoundMoney(unitPrice);
    }

    public void SetMinStock(decimal minStockLevel)
    {
        if (minStockLevel < 0)
            throw new ValidationException("Minimum stok negatif olamaz.");
        MinStockLevel = Numbers.RoundQuantity(minStockLevel);
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        Touch();
    }

    /// <summary>1 birimin kullanıcıya gösterilen kısa adı.</summary>
    public string UnitLabel => SaleUnit switch
    {
        SaleUnit.Gram => "gr",
        SaleUnit.Kilogram => "kg",
        SaleUnit.Milliliter => "ml",
        SaleUnit.Piece => "adet",
        _ => "birim"
    };

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Ürün adı boş olamaz.");
        Name = name.Trim();
    }

    private void SetStock(decimal stockQuantity)
    {
        if (stockQuantity < 0)
            throw new ValidationException("Stok miktarı negatif olamaz.");
        StockQuantity = Numbers.RoundQuantity(stockQuantity);
    }
}
