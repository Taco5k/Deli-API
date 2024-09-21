using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class OrderFilter : BaseFilter 
    {
        public string? UserId { get; set; }
        public string? PhoneNumber { get; set; }
        public string? FullName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }=DateTime.Now;
        public OrderStatus? OrderStatus { get; set; }
        public bool ShowPreparingForDeliveryAndDeliveringOnly { get; set; }
        public string? Note { get; set; }
        public double? Rating { get; set; }
 
        public Guid? AddressId { get; set; }
        public string? OrderNumber { get; set; }
        public bool? IsCashierOrder { get; set; }
        public bool? IsCashierOrderCompleted { get; set; }
        public Guid? InventoryId { get; set; }
        public Guid? CashierCustomerId { get; set; }
        public Guid? DeliveryId { get; set; }
        public bool? IsRequestedForTransfer { get; set; }
        
    }
}
