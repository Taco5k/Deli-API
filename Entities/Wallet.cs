namespace Deli.Entities
{
    public class Wallet : BaseEntity<Guid>
    {
        public decimal Balance { get; set; }=0;
        public Guid WalletOwnerId { get; set; }
        public WalletOwner WalletOwner { get; set; }
        public string? WalletName { get; set; }
    }
}
