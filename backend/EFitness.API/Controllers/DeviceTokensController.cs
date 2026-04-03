using EFitness.API.Contracts.Notifications;
using EFitness.Application.Abstractions;
using EFitness.Domain.Entities.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EFitness.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class DeviceTokensController : ControllerBase
    {
        private readonly IAppDbContext _db;

        public DeviceTokensController(IAppDbContext db)
        {
            _db = db;
        }

        private int GetCurrentUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userId!);
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterDeviceTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Token))
                return BadRequest("Token is required.");

            var userId = GetCurrentUserId();

            var existing = await _db.UserDeviceTokens
                .FirstOrDefaultAsync(t => t.UserId == userId && t.Token == request.Token);

            if (existing is null)
            {
                var entity = new UserDeviceTokenEntity
                {
                    UserId = userId,
                    Token = request.Token,
                    IsActive = true
                };

                _db.UserDeviceTokens.Add(entity);
            }
            else
            {
                existing.IsActive = true; 
            }

            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
