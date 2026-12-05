using Aktar.Core.Common;
using Aktar.Core.Enums;

namespace Aktar.Core.Entities;

/// <summary>Bir satış fişi. Toplam, kalemlerden ve indirimden hesaplanır.</summary>
public class Sale : BaseEntity
{
    private readonly List<SaleItem> _items = new();

    public int? CustomerId { get; private set; }
    public Customer? Customer { get; private set; }

    public int EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;

    public DateTime SoldAt { get; private set; } = DateTime.Now;
    public SaleStatus Status { get; private set; } = SaleStatus.Open;
    public decimal DiscountAmount { get; private set; }
    public string? Note { get; private set; }

    public Payment? Payment { get; private set; }
    public IReadOnlyCollection<SaleItem> Items => _items;

    public decimal SubTotal => _items.Sum(i => i.LineTotal);
    public decimal Total => Numbers.RoundMoney(SubTotal - DiscountAmount);

    protected Sale() { }

    public Sale(Employee employee, Customer? customer = null, string? note = null, DateTime? soldAt = null)
    {
        Employee = employee ?? throw new ValidationException("Satış için personel zorunludur.");
        EmployeeId = employee.Id;
        Customer = customer;
        CustomerId = customer?.Id;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        SoldAt = soldAt ?? DateTime.Now;
    }

    public SaleItem AddItem(Product product, decimal quantity)
    {
        EnsureOpen();
        if (product is null)
            throw new ValidationException("Sepete eklenecek ürün seçilmedi.");
        if (quantity <= 0)
            throw new ValidationException("Miktar sıfırdan büyük olmalıdır.");
        if (product.SaleUnit == SaleUnit.Piece && quantity != decimal.Truncate(quantity))
            throw new ValidationException("Adetle satılan ürünlerde miktar tam sayı olmalıdır.");

        quantity = Numbers.RoundQuantity(quantity);

        var existing = _items.FirstOrDefault(i =>
            i.ProductId == product.Id && (product.Id != 0 || ReferenceEquals(i.Product, product)));

        if (existing is not null)
        {
            existing.Increase(quantity);
            return existing;
        }

        var item = new SaleItem(product, quantity);
        _items.Add(item);
        return item;
    }

    public void RemoveItem(int productId)
    {
        EnsureOpen();
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            throw new NotFoundException("Sepette bu ürün bulunamadı.");
        _items.Remove(item);
    }

    public void ChangeQuantity(int productId, decimal quantity)
    {
        EnsureOpen();
        if (quantity <= 0)
        {
            RemoveItem(productId);
            return;
        }

        var item = _items.FirstOrDefault(i => i.ProductId == productId)
                   ?? throw new NotFoundException("Sepette bu ürün bulunamadı.");

        if (item.Product.SaleUnit == SaleUnit.Piece && quantity != decimal.Truncate(quantity))
            throw new ValidationException("Adetle satılan ürünlerde miktar tam sayı olmalıdır.");

        item.ChangeQuantity(quantity);
    }

    public void ApplyDiscount(decimal amount)
    {
        EnsureOpen();
        if (amount < 0)
            throw new ValidationException("İndirim negatif olamaz.");
        if (amount > SubTotal)
            throw new ValidationException("İndirim, ara toplamdan büyük olamaz.");

        DiscountAmount = Numbers.RoundMoney(amount);
    }

    public void Complete()
    {
        EnsureOpen();
        if (_items.Count == 0)
            throw new ValidationException("Boş satış tamamlanamaz.");
        Status = SaleStatus.Completed;
        Touch();
    }

    public void Cancel()
    {
        if (Status == SaleStatus.Completed)
            throw new ValidationException("Tamamlanmış satış iptal edilemez.");
        Status = SaleStatus.Cancelled;
        Touch();
    }

    private void EnsureOpen()
    {
        if (Status != SaleStatus.Open)
            throw new ValidationException("Yalnızca açık satış üzerinde değişiklik yapılabilir.");
    }
}
