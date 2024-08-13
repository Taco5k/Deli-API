using System.ComponentModel.DataAnnotations;
using Deli.Entities;
using Microsoft.EntityFrameworkCore;

namespace Deli.DATA.DTOs.CashierOrderLog;

public class CashierOrderFormDto
{
    [MinLength(1)]
    public List<CashierOrderItemFormDto> items { get; set; }

    
    //public decimal PaidPrice { get; set; }
    [Required]
    public string? PhoneNumber { get; set; }
    [Required]
    public string? FullName { get; set; }
}