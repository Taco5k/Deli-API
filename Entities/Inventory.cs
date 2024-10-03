namespace Deli.Entities
{
    public class Inventory : WalletOwner
    {
       
        public Inventory()
        {
            OwnerType = WalletOwnerType.Inventory;
        }
        public override string FullName
        {
            get { return this.Name; }
            set { this.Name = value; }
        }
        public string? Name { get; set; }
      
        public string? ArName { get; set; }
        public Guid? GovernorateId { get; set; }
        
        public Governorate? Governorate { get; set; }
       
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        //public List<Item>? Items { get; set; }
        //public List<InventoryItem>? InventoryItems { get; set; }
    }
}
