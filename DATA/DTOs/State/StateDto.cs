namespace Deli.DATA.DTOs
{

    public class StateDto : BaseDto<Guid>
    {
     public string? Name { get; set; }
     public Guid? GovernorateId { get; set; }
    }
}
