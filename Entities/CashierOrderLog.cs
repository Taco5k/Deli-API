using Microsoft.EntityFrameworkCore;

namespace Deli.Entities;

public class CashierOrderLog : BaseEntity<Guid>
{
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Order Order { get; set; }
    public Guid OrderId { get; set; }
    
    public DateTime Date { get; set; }
    public decimal PaidPrice { get; set; }
    public decimal TotalPaidPrice { get; set; }
    public decimal RemainingPrice { get; set; }
}