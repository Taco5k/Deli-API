using System.ComponentModel.DataAnnotations.Schema;

namespace Deli.Entities
{
    public class Review : BaseEntity<Guid>
    {
        public string? Comment { get; set; }
        public int? Rating { get; set; }
        public Guid? ItemId { get; set; }
        public Item? Item { get; set; }
       [ForeignKey(nameof(UserId))]
        public Guid? UserId { get; set; }
        public AppUser? User { get; set; }
    }
}
