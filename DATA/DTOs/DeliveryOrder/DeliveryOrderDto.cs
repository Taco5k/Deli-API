namespace Deli.DATA.DTOs
{

    public class DeliveryOrderDto : BaseDto<Guid>
    {
        public Guid? DeliveryId { get; set; }
        public string? DeliveryFullName { get; set; }
        public string? DeliveryPhoneNumber { get; set; }
        public string? DeliveryImage { get; set; }

        public List<DeliveryOrderItemDto> Items { get; set; }
    }
}
