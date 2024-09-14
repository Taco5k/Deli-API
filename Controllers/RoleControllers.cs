using Deli.DATA.DTOs.roles;
using Deli.DATA.DTOs.Roles;
using Deli.Helpers;
using Deli.Services;
using Deli.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Deli.Controllers
{
    
     [ServiceFilter(typeof(AuthorizeActionFilter))]

    public class RolesController : BaseController
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<Respons<RoleDto>>> GetAll([FromQuery] bool ExcludeUserAndDelivery) => Ok(await _roleService.GetAll(ExcludeUserAndDelivery),0);
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RoleDto>> Create(RoleForm roleForm) => Ok(await _roleService.Add(roleForm));
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<RoleDto>> Update(Guid id, RoleForm roleForm) => Ok(await _roleService.Edit(id, roleForm));
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<RoleDto>> Delete(Guid id) => Ok(await _roleService.Delete(id));
        [Authorize]
        [HttpPut("{id}/permissions")]
        public async Task<IActionResult> AddPermissionToRoleAsync(Guid id, AddPermissionToRoleDto permissions) => Ok(await _roleService.AddPermissionToRole(id, permissions));
        
    }
}