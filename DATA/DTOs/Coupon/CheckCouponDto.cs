namespace Deli.DATA.DTOs;

public class CheckCouponDto
{
    public decimal TotalPriceAfterDiscount { get; set; }
    public decimal Discount { get; set; }
    public bool IsPercentage { get; set; }
    public bool IsFreeShipping { get; set; }
    
}