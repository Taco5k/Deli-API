namespace Deli.DATA.DTOs.Item;

public class ExcelItemDto
{
    
        public string? EnName { get; set; }
        public string? ArName { get; set; }
       // public string EnMainDetails { get; set; }
       // public string ArMainDetails { get; set; }
        //public string? EnDescription { get; set; }
        //public string? ArDescription { get; set; }
        public string? RefNumber { get; set; }
        //public float? AvgRating { get; set; }
        public int? TimesSold { get; set; }
        
        public double? Price { get; set; }
        public int? Quantity { get; set; }
        //public string? CategoryName { get; set; }
        

    
}
public class ExcelFields
{
    public string? EnName { get; set; }
    public string? ArName { get; set; }
    public string EnMainDetails { get; set; }
    public string ArMainDetails { get; set; }
    public string? EnDescription { get; set; }
    public string? ArDescription { get; set; }
    public string? RefNumber { get; set; }
    public Dictionary<string, string> AdditionalInfo{ get; set; }
    public float? AvgRating { get; set; }
    public int? TimesSold { get; set; }
    public int? ReviewsCount { get; set; }
    public double? Price { get; set; }
    public bool? IsActive { get; set; }
    public int? AvailableQuantity { get; set; }
    public int? ReservedQuantity { get; set; }
    public int? TotalQuantity { get; set; }
    public string? CategoryName { get; set; }
    public List<string> Tags { get; set; }

}