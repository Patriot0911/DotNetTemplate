using System.Security.Claims;
using DotNetBase.Persistence.Interfaces;
using Microsoft.AspNetCore.Http;

namespace DotNetBase.Persistence.Services
{
    public class CurrentPrincipalAccessor(IHttpContextAccessor httpContextAccessor) : ICurrentPrincipalAccessor
    {
        private ClaimsPrincipal? _principal;

        public ClaimsPrincipal? Principal => _principal ?? httpContextAccessor.HttpContext?.User;

        public void SetPrincipal(ClaimsPrincipal? principal) => _principal = principal;
    }
}
