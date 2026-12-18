using System.ComponentModel.DataAnnotations;

namespace Deli.DATA.User;

public class ResetPasswordForm
{
    [Required]
    [StringLength(50, MinimumLength = 6)]
    public string NewPassword { get; set; }
}
