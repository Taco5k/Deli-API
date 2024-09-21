using System.ComponentModel.DataAnnotations.Schema;
using Deli.DATA.DTOs;
using Newtonsoft.Json;

namespace Deli.Entities
{
    public class Order : BaseEntity<Guid>
    {
        public Guid? UserId { get; set; }
        
        public Guid? AddId { get; set; }
        
        public string? AddName { get; set; }
        public string? AddFullAddress { get; set; }
        public double? AddLatitude { get; set; }
        public double? AddLongitude { get; set; }
        public Guid? AddGovernorateId { get; set; }
        public Guid? AddStateId { get; set; }
        public string? AddPhoneNumber { get; set; }
    
        
       
        
        public AppUser? User { get; set; }
        
        public Guid? ProviderId { get; set; }
        
        public DateTime? OrderDate { get; set; }
        
        public OrderStatus? OrderStatus { get; set; }
        
        
        public string? Note { get; set; }
        public DateTime? DateOfAccepted { get; set; }
        
        public DateTime? DateOfRejected { get; set; }
        public DateTime? DateOfPreparingToDeliver { get; set; }
        public DateTime? DateOfDelivering { get; set; }
        public DateTime? DateOfCanceled { get; set; }
        public DateTime? DateOfDelivered { get; set; }
        public double? Rating { get; set; }
        [JsonIgnore]

        public List<OrderItem>? OrderItem { get; set; }

        public decimal TotalPrice { get; set; }
        public decimal ItemTotalPrice { get; set; }
        public decimal? DeliveryPrice { get; set; }
        public decimal? CouponDiscount { get; set; }=0;
        
        public string? FullName { get; set; }
        public string? GovernorateName{ get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
       public Guid? InventoryId { get; set; }
       public Inventory? Inventory { get; set; }
        public string? OrderNumber { get; set; }

        public bool IsCashierOrder { get; set; } = false;
        public bool? IsCashierOrderCompleted { get; set; }=false;
        public DateTime? DateOfCashierOrderCompleted { get; set; }
        public AppUser? Cashier { get; set; }
        public Guid? CashierId { get; set; }
        public ICollection<CashierOrderLog> CashierOrderLogs { get; set; } = new List<CashierOrderLog>();
        public decimal? RemainingPrice { get; set; }
        public Guid? CashierCustomerId { get; set; }
        public CashierCustomer? CashierCustomer { get; set; }
        public bool? IsRequestedForTransfer { get; set; } = false;
        public Guid? DeliveryId { get; set; }
        public AppUser? Delivery { get; set; }
    }
    public enum OrderStatus
    {
        Pending = 1,
        Accepted = 2,
        PreparingToDeliver = 3,
        Delivering = 4,
        Delivered = 5, 
        Canceled = 6,   
        Rejected = 7, 
    }
}
