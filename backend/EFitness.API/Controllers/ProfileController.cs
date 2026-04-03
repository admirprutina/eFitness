using EFitness.Application.Modules.Profile.Queries.GetMyProfile;
using EFitness.Application.Modules.Profiles.Commands.Update;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly ISender _sender;

        public ProfileController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<GetMyProfileQueryDto> GetMyProfile(CancellationToken ct)
        {
            return await _sender.Send(new GetMyProfileQuery(), ct);
        }

        [HttpPut("me")]
        [Authorize]
        public async Task<IActionResult> UpdateMyProfile(UpdateMyProfileCommand command, CancellationToken ct)
        {
            await _sender.Send(command, ct);
            return NoContent();
        }
    }
}