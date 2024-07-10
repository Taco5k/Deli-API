namespace Deli.DATA.DTOs.User;

public class UserFilter : BaseFilter
{
    public string? Email { get; set; }
        
    public string? FullName { get; set; }
    public bool? IsUser { get; set; }
    public bool? SortBySuccessfulOrders { get; set; }=false;

    public Guid? RoleId { get; set; }
    public bool? IsSubbedToNews { get; set; }
    
    public bool? IsLocked { get; set; }
    

    
}