namespace Deli.Entities;

public class CashierOrderLog : BaseEntity<Guid>
{
    public decimal TotalPaidPrice { get; set; }
}