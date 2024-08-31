namespace Deli.DATA.DTOs
{

    public class CouponForm 
    {
        public string Code { get; set; }
        public decimal Discount { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int UsageLimit { get; set; }
        public bool IsAvailableForAllUsers { get; set; }=true;
        public List<Guid>? UserIds { get; set; }
        public bool IsPercentage { get; set; }
        public bool IsFreeShipping { get; set; }
    }
}