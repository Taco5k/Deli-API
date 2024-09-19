namespace Deli.DATA.DTOs
{

    public class ShareHolderDto : BaseDto<Guid>
    {   
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public WalletDto? Wallet { get; set; }
        
    }
}
