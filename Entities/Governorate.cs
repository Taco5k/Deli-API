namespace Deli.Entities
{
    public class Governorate : BaseEntity<Guid>
    {
        public string? Name { get; set; }
        public string? ArName { get; set; }
        public List<Inventory>? Inventories { get; set; }=new List<Inventory>();
        public List<State> States { get; set; }=new List<State>();
    }
}
