namespace Deli.DATA.DTOs
{

    public class CouponFilter : BaseFilter 
    {
        public string? Code { get; set; }
        public bool? IsActive { get; set; }
        public decimal? Discount { get; set; }
        public bool? IsAvailableForAllUsers { get; set; }
      
    }
}