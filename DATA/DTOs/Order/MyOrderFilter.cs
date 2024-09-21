using Deli.Entities;

namespace Deli.DATA.DTOs;

public class MyOrderFilter : BaseFilter
{
 
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public OrderStatus? OrderStatus { get; set; }
    public string? Note { get; set; }
    public double? Rating { get; set; }
 
    public Guid? AddressId { get; set; }
    public string? OrderNumber { get; set; }
}