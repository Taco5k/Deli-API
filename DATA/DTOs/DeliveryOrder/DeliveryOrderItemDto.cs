namespace Deli.DATA.DTOs
{

    public class DeliveryOrderItemDto : BaseDto<Guid>
    {
        public Guid? ItemId { get; set; }
        public string? ItemName { get; set; }
    
        public bool? IsPackage { get; set; }
    }
}
