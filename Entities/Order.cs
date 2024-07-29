using Deli.DATA.DTOs;
using Newtonsoft.Json;

namespace Deli.Entities
{
    public class Order : BaseEntity<Guid>
    {
        public Guid? UserId { get; set; }
        
        public AppUser? User { get; set; }
        
        public Guid? ProviderId { get; set; }
        
        public DateTime? OrderDate { get; set; }
        
        public OrderStatus? OrderStatus { get; set; }

        public decimal? Latitude { get; set; }
        
        public decimal? Longitude { get; set; }
        
        public string? Note { get; set; }
        public DateTime? DateOfAccepted { get; set; }
        public DateTime? DateOfCanceled { get; set; }
        public DateTime? DateOfDelivered { get; set; }
        public double? Rating { get; set; }
        [JsonIgnore]

        public List<OrderItem>? OrderItem { get; set; }

        public decimal TotalPrice { get; set; }
        public decimal? DeliveryPrice { get; set; }
        public decimal? CouponDiscount { get; set; }=0;
        
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? StreetAddress { get; set; }
        public Guid? GovernorateId { get; set; }
        public string? GovernorateName{ get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public List<Guid>? InventoryIds { get; set; }
        public List<Inventory>? Inventories { get; set; }
        public long OrderNumber { get; set; }

        public bool IsCashierOrder { get; set; } = false;
        public bool? IsCashierOrderCompleted { get; set; }
        public AppUser? Cashier { get; set; }
        public Guid? CashierId { get; set; }
        public ICollection<CashierOrderLog> CashierOrderLogs { get; set; } = new List<CashierOrderLog>();
        public decimal? CashierTotalPaidPrice { get; set; }
    }
    public enum OrderStatus
    {
        Pending = 1,
        Accepted = 2,
        Shipped= 3, 
        Delivered = 4, 
        Canceled = 5,   
        Rejected = 6, 
    }
}
