namespace Deli.DATA.DTOs
{

    public class TransactionFilter : BaseFilter 
    {
            public Guid? WalletId { get; set; }
            public decimal? MinAmount { get; set; }
            
    }
}
