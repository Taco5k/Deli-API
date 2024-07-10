using System.ComponentModel.DataAnnotations.Schema;

namespace Deli.Entities
{
    public class Package : BaseEntity<Guid>
    {
        public string? Name { get; set; }
        public string? ArName { get; set; }
        public string? Description { get; set; }
        public string? ArDescription { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Image { get; set; }
        public int? TimesSold { get; set; }=0;
        
        
        public List<Item>? Items { get; set; }
        public double? LatestBundlePrice { get; set; }=0;
        public List<Guid>? InActiveItems { get; set; }
        public double? Price { get; set; }
        
    }
}
