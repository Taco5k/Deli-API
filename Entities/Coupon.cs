namespace Deli.Entities
{
    public class Coupon : BaseEntity<Guid>
    {
        public string Code { get; set; }
        public decimal Discount { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int UsageLimit { get; set; }
        public int UsageCount { get; set; }=0;
        public bool IsActive { get; set; }=true;
        public bool IsPercentage { get; set; }=true;
        public bool IsFreeShipping { get; set; }=false;
        public bool IsAvailableForAllUsers { get; set; }=true;
        public List<Guid>? UserIds { get; set; }=new List<Guid>();
        public List<UsedCoupon>? UsedCoupons { get; set; }
    }
}