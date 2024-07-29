using System.ComponentModel.DataAnnotations;
using Deli.Entities;
using Microsoft.EntityFrameworkCore;

namespace Deli.DATA.DTOs.CashierOrderLog;

public class CashierOrderFormDto
{
    [MinLength(1)]
    public List<CashierOrderItemFormDto> items { get; set; }

    [Required]
    public decimal PaidPrice { get; set; }
}