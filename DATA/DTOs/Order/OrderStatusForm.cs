using Deli.Entities;

namespace Deli.DATA.DTOs;

public class OrderStatusForm
{
    public OrderStatus OrderStatus { get; set; }
    public Guid? DeliveryId { get; set; }
}