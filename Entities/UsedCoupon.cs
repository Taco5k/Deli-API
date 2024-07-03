

namespace Deli.Entities
{
    public class UsedCoupon : BaseEntity<Guid>
    {
        public Guid CouponId { get; set; }
        public Coupon Coupon { get; set; }
        public Guid UserId { get; set; }
        public AppUser User { get; set; }
    }
}
