namespace Deli.DATA.DTOs
{

    public class WalletDto
    {
        public Guid? OwnerId { get; set; }
        public OwnerDto Owner { get; set; }
        public decimal Balance { get; set; }
        public string? WalletName { get; set; }
    }
}
