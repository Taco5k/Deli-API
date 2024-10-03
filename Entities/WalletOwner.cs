using System.ComponentModel.DataAnnotations.Schema;

namespace Deli.Entities;

public abstract class WalletOwner : BaseEntity<Guid>
{
    public virtual string? FullName { get; set; }=string.Empty;
    public WalletOwnerType OwnerType { get; set; }
    [ForeignKey(nameof(WalletId))]
    public Guid? WalletId { get; set; }
    public Wallet? Wallet { get; set; }
}
public enum WalletOwnerType
{
    User,
    ShareHolder,
    Inventory,

}