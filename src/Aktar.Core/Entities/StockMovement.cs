using Aktar.Core.Common;
using Aktar.Core.Enums;

namespace Aktar.Core.Entities;

/// <summary>Stok giriş/çıkış hareketi. Stok bakiyesinin denetim izidir.</summary>
public class StockMovement : BaseEntity
{
    public int ProductId { get; private set; }
    public Product Product { get; private set; } = null!;
    public decimal Delta { get; private set; }
    public StockMovementReason Reason { get; private set; }
    public string? Note { get; private set; }
    public DateTime MovedAt { get; private set; }

    protected StockMovement() { }

    public StockMovement(Product product, decimal delta, StockMovementReason reason, string? note = null)
    {
        Product = product ?? throw new ValidationException("Stok hareketi için ürün zorunludur.");
        ProductId = product.Id;
        if (delta == 0)
            throw new ValidationException("Stok hareketi miktarı sıfır olamaz.");

        Delta = Numbers.RoundQuantity(delta);
        Reason = reason;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        MovedAt = DateTime.Now;
    }
}
