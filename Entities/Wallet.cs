namespace Deli.Entities
{
    public class Wallet : BaseEntity<Guid>
    {
        public decimal Balance { get; set; }=0;
        public Guid OwnerId { get; set; }
        public WalletOwner Owner { get; set; }
        public string? WalletName { get; set; }
    }
}
