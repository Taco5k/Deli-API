namespace Deli.DATA.DTOs;

public class OrderItemTransferDto
{
     public Guid ItemId { get; set; }
     public int Quantity { get; set; }
     public string? ItemName { get; set; }
     
     
}