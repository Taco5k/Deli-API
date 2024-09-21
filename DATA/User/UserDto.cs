using Deli.Entities;

namespace Deli.DATA.DTOs.User
{
    public class UserDto : BaseDto<Guid>
    {
        public Guid? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? Role { get; set; }
        public Guid? InventoryId { get; set; }
        public string? InventoryName { get; set; }
        
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        
        public string? FullName { get; set; }
        public string? Image { get; set; }
        
        public bool? IsLocked { get; set; }
        public bool? IsUser { get; set; }
        
        public string Token { get; set; }
         //public Guid? AddressId { get; set; }
        public bool? IsSubbedToNews { get; set; }
        public string? SubbedEmail { get; set; }
        public bool? OTPRequired { get; set; }
        public int? SuccessfullOrders { get; set; }=0;
        public UserType UserType { get; set; }
        public Guid? VehicleId { get; set; }
        public VehicleDto? Vehicle { get; set; }
        public decimal? financialstatement { get; set; }=0;
        public bool? HasNoDeliveryOrders { get; set; }=true;
        public Language? language { get; set; }
        public WalletDto? Wallet { get; set; }


    }
}