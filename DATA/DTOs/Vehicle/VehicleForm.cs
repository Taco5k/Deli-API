using System.ComponentModel.DataAnnotations;

namespace Deli.DATA.DTOs
{

    public class VehicleFormDto
    {
        public Guid? GovernorateId { get; set; }


        [Required] public string Number { get; set; }
    
        [Required]
        public string Model { get; set; }
    
        [Required]
        public string ChassicNumber { get; set; }

        public string? Color { get; set; }
    }
}
