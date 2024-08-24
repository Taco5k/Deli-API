namespace Deli.DATA.DTOs
{

    public class CouponUpdate
    {
        public decimal? Discount { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? UsageLimit { get; set; }
        public bool?IsAvailableForAllUsers { get; set; }
        public List<Guid>? UserIds { get; set; }
        public bool? IsActive { get; set; }
        public bool IsPercentage { get; set; }
        public bool IsFreeShipping { get; set; }
    }
}