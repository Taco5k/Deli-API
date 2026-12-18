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
            if (!context.HttpContext.User.Identity.IsAuthenticated)
            {
                // User is not authenticated; proceed with the action
                await next();
                return;
            }

            var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;

            if (actionDescriptor == null)
            {
                // Action descriptor is null; proceed with the action
                await next();
                return;
            }

            // Check if AllowAnonymous attribute is applied
            var allowAnonymous = actionDescriptor.ControllerTypeInfo.GetCustomAttributes(true)
                                     .OfType<AllowAnonymousAttribute>()
                                     .Any()
                                 || actionDescriptor.MethodInfo.GetCustomAttributes(true)
                                     .OfType<AllowAnonymousAttribute>()
                                     .Any();

            if (allowAnonymous)
            {
                // Allow access if the AllowAnonymous attribute is applied
                await next();
                return;
            }

           

            // Extract controller and action names
            string controllerName = actionDescriptor.ControllerName;
            string actionName = GetCrudType(actionDescriptor);

            string requiredPermission = $"{controllerName.ToKebabCase()}.{actionName.ToKebabCase()}";

            bool hasPermission = await UserHasPermission(context.HttpContext.User, requiredPermission);

            if (!hasPermission)
            {
                // User does not have permission; return a ForbidResult
                context.Result = new ForbidResult();
                return;
            }

            // User has permission; proceed with the action
            await next();
        }

        private async Task<bool> UserHasPermission(ClaimsPrincipal user, string permission)
        {
            var userIdStr = user.FindFirstValue(ClaimTypes.NameIdentifier);
            //var role = user.FindFirstValue(ClaimTypes.Role);
            if (!Guid.TryParse(user.FindFirstValue("DynamicRoleId"), out var roleId))
            {
                return false;
            }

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