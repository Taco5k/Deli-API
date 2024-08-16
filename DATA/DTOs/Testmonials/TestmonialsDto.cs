namespace Deli.DATA.DTOs
{

    public class TestmonialsDto : BaseDto<Guid>
    {
        public string? Name { get; set; } 
        public string? EnName { get; set; }
        public string? ArName { get; set; }
        public string? Position{ get; set; }
        public string? EnPosition{ get; set; }
        public string? ArPosition{ get; set; }
        public string? Image { get; set; } 
        public string? Comment { get; set; }
        public int Rating { get; set; } 
    }
}
