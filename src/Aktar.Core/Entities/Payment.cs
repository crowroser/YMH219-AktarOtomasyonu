using Aktar.Core.Common;
using Aktar.Core.Enums;

namespace Aktar.Core.Entities;

/// <summary>Satışa ait ödeme kaydı.</summary>
public class Payment : BaseEntity
{
    public int SaleId { get; private set; }
    public Sale Sale { get; private set; } = null!;
    public PaymentMethod Method { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime PaidAt { get; private set; }

    protected Payment() { }

    public Payment(Sale sale, PaymentMethod method, decimal amount)
    {
        Sale = sale ?? throw new ValidationException("Ödeme için satış zorunludur.");
        SaleId = sale.Id;
        if (amount <= 0)
            throw new ValidationException("Ödeme tutarı sıfırdan büyük olmalıdır.");

        Method = method;
        Amount = Numbers.RoundMoney(amount);
        PaidAt = DateTime.Now;
    }
}
