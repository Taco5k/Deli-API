using System.ComponentModel.DataAnnotations.Schema;

namespace Deli.Entities
{
    public class AppUser : WalletOwner
    {
        public AppUser()
        {
            OwnerType = WalletOwnerType.User;
        }
        public Role? Role { get; set; }
        public Guid? RoleId { get; set; }
        
        public Guid? InventoryId { get; set; }
        
        public Inventory? Inventory { get; set; }
        
        public List<Address>? Addresses { get; set; }

        public Cart Cart { get; set; }
        
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Password { get; set; }
        public string? Image { get; set; }
        public UserType UserType { get; set; }
        
        public bool IsSubbedToNews { get; set; } = false;
        public string? SubbedEmail { get; set; }
        
        public bool IsLocked { get; set; }=false;
        
        
        public string? OTP { get; set; }
        public DateTime? OTPExpiration { get; set; }
        public string? ResetPasswordToken { get; set; }
        public DateTime? ResetPasswordExpiration { get; set; }
        public bool OTPrequired { get; set; } = true;


        public bool IsActive { get; set; } = true;

        public int? SuccessfullOrders { get; set; }=0;
        

        public string? FacebookId { get; set; }
        public string? FacebookAccessToken { get; set; }
        
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        [ForeignKey(nameof(VehicleId))]
        public Guid? VehicleId { get; set; }
        
        public Vehicle? Vehicle { get; set; }
        public decimal? financialstatement { get; set; }=0;
        public Language? language { get; set; } = Language.en;
        
    }
    public enum UserType
    {
        USER,
        DELIVERY,
        ADMIN,
    }
    public enum Language
    {
        ar,
        en
    }

    

  
}