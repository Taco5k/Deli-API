namespace Deli.Entities
{
    public class Questions : BaseEntity<Guid>
    {
        public string? Question { get; set; } = "";
        public string? ArQuestion { get; set; } = "";
        public string? Answer { get; set; } = "";
        public string? ArAnswer { get; set; } = "";
    }
}
