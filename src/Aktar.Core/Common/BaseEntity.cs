namespace Aktar.Core.Common;

/// <summary>
/// Tüm kalıcı varlıkların ortak tabanı. Kimlik ve zaman damgaları burada tutulur.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; protected set; }
    public DateTime CreatedAt { get; private set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; private set; }

    public void Touch() => UpdatedAt = DateTime.Now;
}
