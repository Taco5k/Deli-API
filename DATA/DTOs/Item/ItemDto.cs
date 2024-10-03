namespace Deli.DATA.DTOs.Item
{

    public class ItemDto : BaseDto<Guid>
    {
        public string? Name { get; set; }
        public string? EnName { get; set; }
        public string? ArName { get; set; }
        public  string MainDetails { get; set; }
        public string EnMainDetails { get; set; }
        public string ArMainDetails { get; set; }
        public string? Description { get; set; }
        public string? EnDescription { get; set; }
        public string? ArDescription { get; set; }
        public string? RefNumber { get; set; }
        public Dictionary<string, string> AdditionalInfo{ get; set; }
        public float? AvgRating { get; set; }
        public int? TimesSold { get; set; }
        public int? ReviewsCount { get; set; }
        public string? MainImage { get; set; }
        public string? Video { get; set; }
        public string[] imaages { get; set; }
        public double? Price { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsWishlist { get; set; }
        public double? SalePrice { get; set; }
        public double? SalePercintage { get; set; }
        public SalePeriod? SalePeriod { get; set; }
        public bool? IsAddedToCart { get; set; }
        public int? QuantityAddedToCart { get; set; }=0;
        public DateTime? SaleStartDate { get; set; }
        public DateTime? SaleEndDate { get; set; }
        public int? AvailableQuantity { get; set; }
        public int? ReservedQuantity { get; set; }
        public int? TotalQuantity { get; set; }
       // public Guid? InventoryId { get; set; }
        public Guid? CategoryId { get; set; }
        public string? CategoryName { get; set; }
      //  public string? InventoryName { get; set; }
      //  public string? GovernorateName { get; set; }
        public List<string> Tags { get; set; }

    }
    public enum SalePeriod
    {
        None=1,
        Current=2,
        Upcoming=3,
    }
}
