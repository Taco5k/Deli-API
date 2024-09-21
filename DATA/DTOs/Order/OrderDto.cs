using Deli.DATA.DTOs.User;
using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class OrderDto : BaseDto <Guid>
    {
        public UserDto? User { get; set; }
        
        public string? OrderDate { get; set; }
        public OrderStatus? OrderStatus { get; set; }
        
        public string? Note { get; set; }
        
        public DateTime? DateOfAccepted { get; set; }
        public DateTime? DateOfCanceled { get; set; }
        public DateTime? DateOfDelivered { get; set; }
        public DateTime? DateOfRejected { get; set; }
        public DateTime? DateOfPreparingToDeliver { get; set; }
        public DateTime? DateOfDelivering { get; set; }
        
        public double? Rating { get; set; }
        
        public ICollection<OrderItemDto> OrderItemDto { get; set; }      
        
        public decimal? TotalPrice { get; set; }
        public decimal? ItemTotalPrice { get; set; }
        public decimal? DeliveryPrice { get; set; }
        
        public decimal? CouponDiscount { get; set; }
        
        public string? FullName { get; set; }
        public Guid? AddressId { get; set; }
        
        public Guid? AddId { get; set; }
        
        public string? AddName { get; set; }
        public string? AddFullAddress { get; set; }
        public double? AddLatitude { get; set; }
        public double? AddLongitude { get; set; }
        public Guid? AddGovernorateId { get; set; }
        public string? AddGovernorateName { get; set; }
        public Guid? AddStateId { get; set; }
        public string? AddStateName { get; set; }
        public string? AddPhoneNumber { get; set; }
        public Guid? GovernorateId { get; set; }
        public string? GovernorateName{ get; set; }
        
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        
        public string? OrderNumber { get; set; }

        public string? orderstatus { get; set; }

        public bool? IsCashierOrder { get; set; }
        public bool? IsCashierOrderCompleted { get; set; }
        public Guid? CashierId { get; set; }
        public string? CashierFullName { get; set; }
        public decimal? CashierTotalPaidPrice { get; set; }
        public decimal? RemainingPrice { get; set; }
        public Guid? CashierCustomerId { get; set; }
        public CashierCustomerDto? CashierCustomer { get; set; }
        public Guid? DeliveryId { get; set; }
        public Guid? InventoryId { get; set; }
        public string? InventoryName { get; set; }
        public bool? IsRequestedForTransfer { get; set; }
        
        
        
        //public bool?  { get; set; }
    }
}
