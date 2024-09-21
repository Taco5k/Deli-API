namespace Deli.Entities
{
    public class Transaction : BaseEntity<Guid>
    {
        public Guid? FromWalletId { get; set; }
        public Wallet? FromWallet { get; set; }
        public Guid ToWalletId { get; set; }
        public Wallet ToWallet { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public TransactionType TransactionType { get; set; }=TransactionType.Custom;
        
    }
    public enum TransactionType
    {
        FromCustomerToDelegator,
        FromDelegatorToInventory,
        FromCashierSystemToInventory,
        Custom
    }
    
}
