using Deli.Entities;

namespace Deli.DATA.DTOs.CashierOrderLog;

public class CashierOrderLogDto : BaseDto<Guid>
{
    public Guid OrderId { get; set; }
    
    public DateTime Date { get; set; }
    public decimal PaidPrice { get; set; }
    public decimal TotalPaidPrice { get; set; }
    public decimal RemainingPrice { get; set; }
}