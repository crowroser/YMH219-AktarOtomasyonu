using Aktar.Core.Common;

namespace Aktar.Core.Entities;

/// <summary>Dükkân müşterisi; sadakat puanı biriktirir.</summary>
public class Customer : Person
{
    private readonly List<Sale> _sales = new();

    public int LoyaltyPoints { get; private set; }
    public IReadOnlyCollection<Sale> Sales => _sales;

    protected Customer() { }

    public Customer(string fullName, string? phone = null, string? email = null) : base(fullName, phone, email) { }

    public void Update(string fullName, string? phone, string? email)
    {
        SetFullName(fullName);
        SetContact(phone, email);
        Touch();
    }

    public void AddPoints(decimal saleTotal)
    {
        if (saleTotal <= 0)
            return;

        // Her 10 TL için 1 puan.
        LoyaltyPoints += (int)Math.Floor(saleTotal / 10m);
        Touch();
    }

    public void RedeemPoints(int points)
    {
        if (points <= 0)
            throw new ValidationException("Kullanılacak puan sıfırdan büyük olmalıdır.");
        if (points > LoyaltyPoints)
            throw new ValidationException($"Müşterinin yalnızca {LoyaltyPoints} puanı var.");

        LoyaltyPoints -= points;
        Touch();
    }
}
