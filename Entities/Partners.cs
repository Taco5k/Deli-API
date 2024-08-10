namespace Deli.Entities
{
    public class Partners : BaseEntity<Guid>
    {
            public string? Name { get; set; } = "";
            public string? Logo { get; set; } = "";
    }
}
