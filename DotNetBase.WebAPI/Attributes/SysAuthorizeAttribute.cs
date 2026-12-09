using DotNetBase.Domain.Enums;
using DotNetBase.Persistence.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DotNetBase.WebAPI.Attributes
{
    // [SysAuthorize]                 → authenticated user (401 otherwise)
    // [SysAuthorize(AuthRole.Admin)] → authenticated user with one of the roles (403 otherwise)
    public class SysAuthorizeAttribute(params AuthRole[] roles) : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (roles.Length == 0) return;
            if (context.ActionDescriptor.EndpointMetadata.Any(m => m is IAllowAnonymous)) return;

            var user = context.HttpContext.User;
            if (user.Identity?.IsAuthenticated != true) return; // the [Authorize] part already returns 401

            var hasRole = user.FindAll(AuthClaims.Role)
                .Any(c => Enum.TryParse<AuthRole>(c.Value, out var role) && roles.Contains(role));

            if (!hasRole)
                context.Result = new ForbidResult();
        }
    }
}
