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
        public Guid? UserId { get; set; }
        
        public DateTime? OrderDate { get; set; } = DateTime.UtcNow;
        public string? Note { get; set; }
        //[Required] public List<OrderItemForm> ItemId { get; set; }
        [Required]
        public string? FirstName { get; set; }
        [Required]
        public string? LastName { get; set; }
        [Required]
        public string? StreetAddress { get; set; }
        [Required]
        
        public double? Latitude { get; set; }
        [Required]
        public double? Longitude { get; set; }
        [Required]
        public Guid GovernorateId { get; set; }
        //public string? GovernorateName{ get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? PhoneNumber { get; set; }
        public string? CouponCode { get; set; }
    }
    
}
