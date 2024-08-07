namespace Deli.DATA.DTOs
{

    public class StateFilter : BaseFilter 
    {
        public Guid? GovernorateId { get; set; }
        public string? Name { get; set; }
    }
}
