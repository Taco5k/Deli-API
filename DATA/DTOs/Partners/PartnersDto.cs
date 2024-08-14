namespace Deli.DATA.DTOs
{

    public class PartnersDto : BaseDto<Guid>
    {
        public string? Name { get; set; } 
        public string? Logo { get; set; } 
    }
}
