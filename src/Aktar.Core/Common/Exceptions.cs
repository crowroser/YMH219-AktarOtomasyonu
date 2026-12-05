namespace Aktar.Core.Common;

/// <summary>İş kuralı ihlallerinde kullanılan taban istisna.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>Girdi doğrulama hatalarında kullanılır; kullanıcıya doğrudan gösterilir.</summary>
public class ValidationException : DomainException
{
    public ValidationException(string message) : base(message) { }
}

/// <summary>İstenen kayıt bulunamadığında kullanılır.</summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string message) : base(message) { }
}

/// <summary>Stok yetersiz olduğunda kullanılır.</summary>
public class InsufficientStockException : DomainException
{
    public InsufficientStockException(string message) : base(message) { }
}

/// <summary>Kimlik doğrulama başarısız olduğunda kullanılır.</summary>
public class AuthenticationException : DomainException
{
    public AuthenticationException(string message) : base(message) { }
}
