using Deli.DATA.DTOs.roles;
using Deli.Helpers;
using Deli.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using TextExtensions;

namespace Deli.Controllers{
    [ServiceFilter(typeof(AuthorizeActionFilter))]
    public class PermissionsController : BaseController{
        private readonly IActionDescriptorCollectionProvider _actionDescriptorCollectionProvider;
        private readonly IRoleService _roleService;

        public PermissionsController(IActionDescriptorCollectionProvider actionDescriptorCollectionProvider,
            IRoleService roleService) {
            _actionDescriptorCollectionProvider = actionDescriptorCollectionProvider;
            _roleService = roleService;
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<AllPermissionsDto>> GetAll([FromQuery] PermissionsFilter filter) =>
            Ok(await _roleService.GetAllPermissions(filter));

        private bool HasAuthorizeActionFilter(ControllerActionDescriptor descriptor) {
            return descriptor.ControllerTypeInfo.GetCustomAttributes(typeof(ServiceFilterAttribute), true)
                .Concat(descriptor.MethodInfo.GetCustomAttributes(typeof(ServiceFilterAttribute), true))
                .Any(attr => attr is ServiceFilterAttribute serviceFilterAttr &&
                             serviceFilterAttr.ServiceType == typeof(AuthorizeActionFilter));
        }

        private string GetCrudType(ControllerActionDescriptor descriptor) {
            return descriptor.ActionName.ToKebabCase();
        }
        [AllowAnonymous]        
        [HttpGet("my-permissions")]
        public async Task<ActionResult<AllPermissionsDto>> MyPermissions() => Ok(await _roleService.MyPermissions(Id));
    }
}