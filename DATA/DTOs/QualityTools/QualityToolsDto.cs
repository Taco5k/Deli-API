namespace Deli.DATA.DTOs
{

    public class QualityToolsDto : BaseDto<Guid>
    {
        public string? Title { get; set; }
        public string? EnTitle { get; set; }
        public string? ArTitle { get; set; }
        public string? Description { get; set; }
        public string? EnDescription { get; set; }
        public string? ArDescription { get; set; }
        public string? Image { get; set; }
        public string? RedirectButton { get; set; }
        public string? EnRedirectButton { get; set; }
        public string? ArRedirectButton { get; set; }
        public List<string>? features { get; set; } = new List<string>();
        public List<string>? Enfeatures { get; set; } = new List<string>();
        public List<string>? Arfeatures { get; set; } = new List<string>();
    }
}
