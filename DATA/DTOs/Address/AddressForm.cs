using System.ComponentModel.DataAnnotations;

namespace Deli.DATA.DTOs
{

    public class AddressForm 
    {
        public string? Name { get; set; }
        [Required]
        public string FullAddress { get; set; }
        [Required]
        public double Latitude { get; set; }
        [Required]
        public double Longitude { get; set; }
        [Required]
       
        public Guid GovernorateId { get; set; }
        public Guid StateId { get; set; }
        public string? PhoneNumber { get; set; }

    }
}
