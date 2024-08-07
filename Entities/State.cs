namespace Deli.Entities
{
    public class State : BaseEntity<Guid>
    {
        public string? Name { get; set; }
        public string? ArName { get; set; }
        public Guid? governorateId { get; set; }
        public Governorate? Governorate { get; set; }
    }
}
