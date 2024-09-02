namespace Deli.Entities
{
    public class Email : BaseEntity<Guid>
    {
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public Guid? SenderId { get; set; }
        public AppUser? Sender { get; set; }
        
    }
}
