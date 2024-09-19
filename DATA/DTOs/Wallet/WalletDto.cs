namespace Deli.DATA.DTOs
{

    public class WalletDto :BaseDto<Guid>
    {
        public Guid? WalletOwnerId { get; set; }
       // public WalletOwnerDto WalletOwner { get; set; }
        public decimal Balance { get; set; }
        public string? WalletName { get; set; }
        public WalletType? walletType { get; set; }
    }
}
