using System.Security.Claims;
using EFitness.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace EFitness.API.Common
{
    public sealed class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _http;

        public CurrentUserService(IHttpContextAccessor http)
        {
            _http = http;
        }

        public int GetUserId()
        {
            var userIdStr = _http.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdStr) || !int.TryParse(userIdStr, out var id))
                throw new InvalidOperationException("User id is missing in token.");
            return id;
        }

        public string GetRole()
        {
            var role = _http.HttpContext?.User?.FindFirstValue(ClaimTypes.Role);
            if (string.IsNullOrWhiteSpace(role))
                throw new InvalidOperationException("User role is missing in token.");
            return role;
        }
    }
}
