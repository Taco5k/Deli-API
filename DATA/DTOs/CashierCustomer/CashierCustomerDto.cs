namespace Deli.DATA.DTOs
{

    public class CashierCustomerDto : BaseDto<Guid>
    {
            public string? FullName { get; set; }
            public string? phoneNumber { get; set; }
    }   
}
