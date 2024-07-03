using System.ComponentModel.DataAnnotations;

namespace Deli.DATA.DTOs.roles
{
    public class RoleForm
    {
        [Required]
        public string Name { get; set; }
    }
}