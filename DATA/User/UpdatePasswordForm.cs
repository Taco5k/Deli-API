using System.ComponentModel.DataAnnotations;

namespace Deli.DATA.User;

public class UpdatePasswordForm
{
    [Required]
    public string OldPassword { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 6)]
    public string NewPassword { get; set; }
}