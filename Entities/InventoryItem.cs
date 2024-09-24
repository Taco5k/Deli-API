namespace Deli.Entities
{
    public class InventoryItem : BaseEntity<Guid>
    {  
        public Guid ItemId { get; set; }
        public Item? Item { get; set; }
        public Guid InventoryId { get; set; }
        public Inventory? Inventory { get; set; }
        public Guid? GovernorateId { get; set; }
        public int? AvailableQuantity { get; set; }=0;
        public int? ReservedQuantity { get; set; }=0;
        public int? TotalQuantity { get; set; }=0;
        
    }
}
