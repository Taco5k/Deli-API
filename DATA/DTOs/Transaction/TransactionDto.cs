namespace Deli.DATA.DTOs
{

    public class TransactionDto
    {
        public Guid? FromWalletId { get; set; }
        public TransactionWalletDto? FromWallet { get; set; }
        public Guid ToWalletId { get; set; }
        public TransactionWalletDto ToWallet { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}
