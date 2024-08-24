namespace Deli.DATA.DTOs
{

    public class CouponDto : BaseDto<Guid>
    {
        public string Code { get; set; }
        public decimal Discount { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public int UsageLimit { get; set; }
        public int UsageCount { get; set; }
        public bool IsAvailableForAllUsers { get; set; }
        public List<Guid> UserIds { get; set; }
        public List<Guid> UsersWhoUsedtheCoupon { get; set; }
        public bool IsPercentage { get; set; }
        public bool IsFreeShipping { get; set; }
    }
    
}