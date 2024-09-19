using System.Runtime.InteropServices.JavaScript;

namespace Deli.DATA.DTOs
{

    public class TransactionFilter : BaseFilter 
    {
           public Guid? InvetoryId { get; set; }
           public DateTime? StartDate { get; set; }
           public DateTime? EndDate { get; set; }
        
        public Guid? WalletId { get; set; }
            public decimal? MinAmount { get; set; }
            public decimal? MaxAmount { get; set; }
            
    }
}
