namespace Deli.DATA.DTOs
{

    public class VehicleFilter : BaseFilter
    {
        public Guid? GovernorateId { get; set; }

        public string? Number { get; set; }
        public string? Model { get; set; }
        public string? ChassicNumber { get; set; }
        public string? Color { get; set; }
        public bool? ShowNonOwnedVehiclesOnly { get; set; }
    }

}
