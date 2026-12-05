namespace Aktar.Core.Enums;

public enum ProductKind
{
    Spice = 0,
    HerbalTea = 1,
    NaturalOil = 2,
    DriedFruit = 3,
    Mixture = 4,
    Other = 5
}

public enum SaleUnit
{
    Gram = 0,
    Kilogram = 1,
    Milliliter = 2,
    Piece = 3
}

public enum SaleStatus
{
    Open = 0,
    Completed = 1,
    Cancelled = 2
}

public enum PaymentMethod
{
    Cash = 0,
    Card = 1
}

public enum UserRole
{
    Admin = 0,
    Cashier = 1
}

public enum StockMovementReason
{
    Purchase = 0,
    Sale = 1,
    Correction = 2,
    Return = 3,
    Waste = 4
}
