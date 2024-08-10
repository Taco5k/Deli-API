namespace Deli.Entities
{
    public class Statistics : BaseEntity<Guid>
    {
        public string? StatName1 { get; set; } = "";
        public string? StatArName1 { get; set; } = "";
        public int? StatCount1 { get; set; } = 0;
        public string? StatName2 { get; set; } = "";
        public string? StatArName2 { get; set; } = "";
        public int? StatCount2 { get; set; } = 0;
        public string? StatName3 { get; set; } = "";
        public string? StatArName3 { get; set; } = "";
        public int? StatCount3 { get; set; } = 0;
        public string? StatName4 { get; set; } = "";
        public string? StatArName4 { get; set; } = "";
        public int? StatCount4 { get; set; } = 0;
        
    }
}
