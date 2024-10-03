namespace Deli.DATA.DTOs
{

    public class WalletFilter : BaseFilter 
    {
            public decimal? MinBalance { get; set; }
            public decimal? MaxBalance { get; set; }
            public WalletType? walletType { get; set; }
    }
}
