// using Deli.Helpers;
// using Deli.Properties;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using System.Threading.Tasks;
// using Deli.DATA.DTOs;
// using Deli.Entities;
// using Deli.Services;
//
// namespace Deli.Controllers
// {
//     public class PermissionsController : BaseController
//     {
//         private readonly IPermissionServices _permissionServices;
//
//         public PermissionsController(IPermissionServices permissionServices)
//         {
//             _permissionServices = permissionServices;
//         }
//
//         
//         [HttpGet]
//         public async Task<ActionResult<List<PermissionDto>>> GetAll([FromQuery] PermissionFilter filter) => Ok(await _permissionServices.GetAll(filter) , filter.PageNumber , filter.PageSize);
//
//         
//         [HttpPost]
//         public async Task<ActionResult<Permission>> Create([FromBody] PermissionForm permissionForm) => Ok(await _permissionServices.Create(permissionForm));
//
//         
//         [HttpPut("{id}")]
//         public async Task<ActionResult<Permission>> Update([FromBody] PermissionUpdate permissionUpdate, Guid id) => Ok(await _permissionServices.Update(id , permissionUpdate));
//
//         
//         [HttpDelete("{id}")]
//         public async Task<ActionResult<Permission>> Delete(Guid id) =>  Ok( await _permissionServices.Delete(id));
//         
//     }
// }
