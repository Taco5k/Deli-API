using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Deli.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Deli.DATA.DTOs
{

    public class OrderForm
    { 
        [JsonIgnore]
        [BindNever]
        public DateTime? OrderDate { get; set; } = DateTime.UtcNow;
        public string? Note { get; set; }
        //[Required] public List<OrderItemForm> ItemId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? StreetAddress { get; set; }
        
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        
        public Guid? GovernorateId { get; set; }
        //public string? GovernorateName{ get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CouponCode { get; set; }

        
        
        
    }
    
}
