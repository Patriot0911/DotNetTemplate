using DotNetBase.Domain.Enums;
using DotNetBase.Persistence.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace DotNetBase.WebAPI.Attributes
{
    public class SysAuthorizeAttribute(params AuthRole[] roles) : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var isAllowAnonymous = context.ActionDescriptor.EndpointMetadata
                .Any(em => em.GetType() == typeof(AllowAnonymousAttribute));

            if (isAllowAnonymous || roles.Length == 0) return;
            var authorized = false;
            var userRoles = context.HttpContext.User.Claims
                .Where(c => c.Type is "role" or ClaimTypes.Role)
                .Select(c => EnumHelper.GetEnumValueFrom<AuthRole>(c.Value))
                .ToList();

            foreach (var role in roles)
            {
                if (!userRoles.Contains(role)) continue;

                authorized = true;
                break;
            }
            if (!authorized)
            {
                context.Result = new Microsoft.AspNetCore.Mvc.UnauthorizedResult();
            }
        }
    }
}
