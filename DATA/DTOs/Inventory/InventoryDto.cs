namespace Deli.DATA.DTOs
{

    public class InventoryDto : BaseDto<Guid>
    {
        public string? Name { get; set; }
        public string? EnName { get; set; }
        public string? ArName { get; set; }
        public Guid? GovernorateId { get; set; }
        public string? GovernorateName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int? NumberOfItems { get; set; }
        public WalletDto? Wallet { get; set; }
        
        
    }
}
