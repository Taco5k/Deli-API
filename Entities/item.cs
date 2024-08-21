namespace Deli.Entities
{
    public class Item : BaseEntity<Guid>
    {
        public string? Name { get; set; }
        public string? ArName { get; set; }
        public  string MainDetails { get; set; }
        public  string? ArMainDetails { get; set; }
        
        public string? Description { get; set; }
        public string? ArDescription { get; set; }
        public string? RefNumber { get; set; }
        public Dictionary<string, string> AdditionalInfo{ get; set; }
        public string? MainImage { get; set; }
        public string[] imaages { get; set; }
        public string? Video { get; set; }
        public double? Price { get; set; }
        public bool IsActive { get; set; } = true;
        public double? SalePrice { get; set; }
        public double? SalePercintage { get; set; }
        public float? AvgRating { get; set; }
        public int? TimesSold { get; set; }=0;
        public DateTime? SaleStartDate { get; set; }
        public DateTime? SaleEndDate { get; set; }
        public int? Quantity { get; set; }
        public List<Guid>? InventoryIds { get; set; }=new List<Guid>();
       // public List<InventoryItem>? InventoryItems { get; set; }=new List<InventoryItem>();
        //public List<Inventory>? Inventorys { get; set; }
        public Guid? CategoryId { get; set; }
        public Category? Category { get; set; }
    
        public Guid? SaleId { get; set; }
        public List<Package> Packages { get; set; }
        public List<Review> Reviews { get; set; }
        public List<ItemTag> ItemTags { get; set; } = new List<ItemTag>();
        


    }
}
