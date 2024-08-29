using System.ComponentModel.DataAnnotations;

namespace Deli.DATA.DTOs
{

    public class DeliveryGuyForm 
    {
        [Required] public Guid VehicleId { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
    
        [Required]
        [MinLength(1)]
        public string FullName { get; set; }
    
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }
}
