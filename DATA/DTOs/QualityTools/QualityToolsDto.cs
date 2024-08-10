namespace Deli.DATA.DTOs
{

    public class QualityToolsDto : BaseDto<Guid>
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        public string? RedirectButton { get; set; }
        public List<string>? features { get; set; } = new List<string>();
    }
}
