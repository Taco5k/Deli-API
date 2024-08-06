namespace Deli.DATA.DTOs;

public class DeliveryPriceDto
{
    public decimal DeliveryPrice { get; set; }
    public bool? ShowWarning { get; set; } = false;
}