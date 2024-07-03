using Deli.Helpers;
using Deli.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Services;

namespace Deli.Controllers
{
    public class RolePermissionsController : BaseController
    {
        private readonly IRolePermissionServices _rolepermissionServices;

        public RolePermissionsController(IRolePermissionServices rolepermissionServices)
        {
            _rolepermissionServices = rolepermissionServices;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<RolePermissionDto>>> GetAll([FromQuery] RolePermissionFilter filter) => Ok(await _rolepermissionServices.GetAll(filter) , filter.PageNumber , filter.PageSize);

        
        [HttpPost]
        public async Task<ActionResult<RolePermission>> Create([FromBody] RolePermissionForm rolepermissionForm) => Ok(await _rolepermissionServices.Create(rolepermissionForm));

        
        [HttpPut("{id}")]
        public async Task<ActionResult<RolePermission>> Update([FromBody] RolePermissionUpdate rolepermissionUpdate, Guid id) => Ok(await _rolepermissionServices.Update(id , rolepermissionUpdate));

        
        [HttpDelete("{id}")]
        public async Task<ActionResult<RolePermission>> Delete(Guid id) =>  Ok( await _rolepermissionServices.Delete(id));
        
    }
}
