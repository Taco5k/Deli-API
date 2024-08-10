namespace Deli.Entities
{
    public class Testmonials : BaseEntity<Guid>
    {
        public string? Name { get; set; } = "";
        public string? ArName { get; set; } = "";
        public string? Position{ get; set; } = "";
        public string? ArPosition{ get; set; } = "";
        public string? Image { get; set; } = "";
        public string? Comment { get; set; } = "";
        public string? ArComment { get; set; } = "";
        public int Rating { get; set; } 
    }
}
