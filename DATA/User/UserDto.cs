using Deli.Entities;

namespace Deli.DATA.DTOs.User
{
    public class UserDto : BaseDto<Guid>
    {
        public Guid? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? Role { get; set; }
        
        public Guid? GovernorateId { get; set; }
        public string? GovernorateName { get; set; }
        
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
       
    }
}