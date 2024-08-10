using Deli.DATA.DTOs.Item;

namespace Deli.DATA.DTOs
{

    public class PackageDto : BaseDto<Guid>
    {
        public string Name { get; set; }
        public string EnName { get; set; }
        public string ArName { get; set; }
        public string Description { get; set; }
        public string EnDescription { get; set; }
        public string ArDescription { get; set; }
        public string Image { get; set; }
        public List<ItemDto> Items { get; set; }
        public bool? IsWishlist { get; set; }
        public bool? IsAddedToCart { get; set; }
        public int? QuantityAddedToCart { get; set; }
        //public double? DiscountPercentage { get; set; }
        public int? TimesSold { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        public double? Price { get; set; }
      
    }
}
