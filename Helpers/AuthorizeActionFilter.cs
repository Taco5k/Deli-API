using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Deli.DATA;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using TextExtensions;
using Tweetinvi.Core.Models;

namespace Deli.Helpers
{
    public class AuthorizeActionFilter : IAsyncActionFilter
    {
        private readonly DataContext _dbContext;

        public AuthorizeActionFilter(DataContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var user = context.HttpContext.User;
            if (!user.Identity.IsAuthenticated)
            {
                await next(); 
                return;
            }
            
            var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
            
            // Check if AllowAnonymous attribute is applied
            var allowAnonymous = actionDescriptor.ControllerTypeInfo.GetCustomAttributes(true).OfType<AllowAnonymousAttribute>().Any()
                                 || actionDescriptor.MethodInfo.GetCustomAttributes(true).OfType<AllowAnonymousAttribute>().Any();

            if (!allowAnonymous)
            {
                string controllerName = actionDescriptor.ControllerName;
                string actionName = GetCrudType(actionDescriptor);

                string requiredPermission = $"{controllerName.ToKebabCase()}.{actionName.ToKebabCase()}";

                bool hasPermission = await UserHasPermission(context.HttpContext.User, requiredPermission);

                if (!hasPermission)
                {
                    context.Result = new ForbidResult();
                    return;
                }
            }

            await next();
        }

        private async Task<bool> UserHasPermission(ClaimsPrincipal user, string permission)
        {
            var userIdStr = user.FindFirstValue(ClaimTypes.NameIdentifier);
            //var role = user.FindFirstValue(ClaimTypes.Role);
            var roleId = Guid.Parse(user.FindFirstValue("DynamicRoleId"));

            if (!Guid.TryParse(userIdStr, out var userId))
            {
                return false;
            }

            var hasPermission = await _dbContext.Roles
                .Where(r => r.Id == roleId)
                .AsNoTracking()
                .Join(_dbContext.RolePermissions, r => r.Id, rp => rp.RoleId, (r, rp) => rp)
                .Join(_dbContext.Permissions, rp => rp.PermissionId, p => p.Id, (rp, p) => p)
                .AnyAsync(p => p.FullName == permission);

            return hasPermission;
        }

        private string GetCrudType(ControllerActionDescriptor descriptor)
        {
            return descriptor.ActionName.ToKebabCase();
        }
    }
}