namespace Deli.Entities
{
    public class AppUser : BaseEntity<Guid>
    {
        public StaticRole StaticRole;
        public Role? Role { get; set; }
        public Guid? RoleId { get; set; }
        
        public Guid? InventoryId { get; set; }
        public Inventory? Inventory { get; set; }
        
        public Governorate? Governorate { get; set; }
        public Guid? GovernorateId { get; set; }

        public Address? Address { get; set; }
        public Guid? AddressId { get; set; }
        public ICollection<Address>? Addresses { get; set; }

        public Cart Cart { get; set; }
        
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Password { get; set; }
        
        public string FullName { get; set; }
        public string? Image { get; set; }
        
        public bool IsSubbedToNews { get; set; } = false;
        public string? SubbedEmail { get; set; }
        
        public bool IsLocked { get; set; }=false;
        public bool? IsUser { get; set; }
        
        public string? OTP { get; set; }
        public bool OTPrequired { get; set; } = true;


        public bool IsActive { get; set; } = true;

        public int? SuccessfullOrders { get; set; }=0;
        

        public string? FacebookId { get; set; }
        public string? FacebookAccessToken { get; set; }
        
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }

    public enum StaticRole // TODO
    {
        SUPERADMIN,
        ADMIN=9,
        USER=20
    }
}