namespace Deli.DATA.DTOs
{

    public class PartnersDto : BaseDto<Guid>
    {
        public string? Name { get; set; } 
        public string? EnName { get; set; }
        public string? ArName { get; set; }
        public string? Logo { get; set; } 
    }
}
