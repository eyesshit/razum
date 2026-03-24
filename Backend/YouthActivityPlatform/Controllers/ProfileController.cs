using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YouthActivityPlatform.DTOs.Shared;
using YouthActivityPlatform.Services;

namespace YouthActivityPlatform.Controllers
{
	[ApiController]
	[Route("api/profile")]
	[Authorize]
	public class ProfileController : ControllerBase
	{
		private readonly IProfileService _profileService;
		public ProfileController(IProfileService profileService) => _profileService = profileService;

		[HttpGet("me")]
		public async Task<IActionResult> GetMyProfile()
		{
			var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
			var profile = await _profileService.GetUserProfileAsync(userId);
			return Ok(profile);
		}

		[HttpGet("organizer/{organizerId}")]
		public async Task<IActionResult> GetOrganizerProfile(int organizerId)
		{
			try
			{
				var profile = await _profileService.GetOrganizerProfileAsync(organizerId);
				return Ok(profile);
			}
			catch (Exception ex)
			{
				return NotFound(new ErrorResponse { Message = ex.Message, Code = 404 });
			}
		}
	}
}