using Aktar.Core.Common;

namespace Aktar.Core.Entities;

/// <summary>Satış fişindeki tek ürün satırı. Satış anındaki fiyat saklanır.</summary>
public class SaleItem : BaseEntity
{
    public int SaleId { get; private set; }
    public Sale Sale { get; private set; } = null!;

    public int ProductId { get; private set; }
    public Product Product { get; private set; } = null!;

    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    public decimal LineTotal => Numbers.RoundMoney(Quantity * UnitPrice);

    protected SaleItem() { }

    internal SaleItem(Product product, decimal quantity)
    {
        Product = product;
        ProductId = product.Id;
        UnitPrice = product.UnitPrice;
        ChangeQuantity(quantity);
    }

    internal void Increase(decimal quantity) => ChangeQuantity(Quantity + quantity);

    internal void ChangeQuantity(decimal quantity)
    {
        if (quantity <= 0)
            throw new ValidationException("Satış satırı miktarı sıfırdan büyük olmalıdır.");
        Quantity = Numbers.RoundQuantity(quantity);
    }
}
