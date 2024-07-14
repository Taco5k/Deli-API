namespace Deli.DATA.DTOs.User
{
    public class UserDto : BaseDto<Guid>
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public bool? IsLocked { get; set; }
        public string Image { get; set; }
        public bool IsUser { get; set; }
        
        public string Email { get; set; }
        public string? Role { get; set; }
        public string Token { get; set; }
         //public Guid? AddressId { get; set; }
        public Guid? GovernorateId { get; set; }
        public bool? IsSubbedToNews { get; set; }
        public string? SubbedEmail { get; set; }
        public bool? OTPRequired { get; set; }
        public Guid? InventroyId { get; set; }
        public Guid? RoleId { get; set; }
        public int? SuccessfullOrders { get; set; }=0;


    }
}