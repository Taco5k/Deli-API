namespace Deli.Entities;

public abstract class WalletOwner : BaseEntity<Guid>
{
    public virtual string? FullName { get; set; }=string.Empty;
    public WalletOwnerType OwnerType { get; set; }
}
public enum WalletOwnerType
{
    User,
    ShareHolder,
    Inventory,

}