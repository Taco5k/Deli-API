namespace Deli.DATA.DTOs.CashierOrderLog;

public class CashierOrderLogDto : BaseDto<Guid>
{
    public decimal? TotalPaidPrice { get; set; }
}