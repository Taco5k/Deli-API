using System.ComponentModel.DataAnnotations;
using Deli.Entities;
using Microsoft.EntityFrameworkCore;

namespace Deli.DATA.DTOs.CashierOrderLog;

public class CashierOrderFormDto
{
    [MinLength(1)]
    public List<CashierOrderItemFormDto> items { get; set; }

    
    //public decimal PaidPrice { get; set; }
    public string? PhoneNumber { get; set; }
   
    public string? FullName { get; set; }
    public decimal? discount { get; set; }
    public bool IsPercentage { get; set; } = false;
    public Guid? CashierCustomerId { get; set; }
}