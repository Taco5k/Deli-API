namespace Deli.DATA.DTOs.cart
{
    public class CartOrderDto
    {
        public Guid Id { get; set; }
        public Guid ItemId { get; set; }
        
        public int Quantity { get; set; }
        public int MaxQuantity { get; set; }
        public string Name { get; set; }
        public double? OriginalPrice { get; set; }
        public double? Price { get; set; }
        public bool? IsPackage { get; set; }
   
        
        public double? Discount { get; set; }
        public string? Image { get; set; }
        
    }
}