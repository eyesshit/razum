using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YouthActivityPlatform.Services;

namespace YouthActivityPlatform.Controllers
{
	[ApiController]
	[Route("api/rating")]
	[Authorize]
	public class RatingController : ControllerBase
	{
		private readonly IRatingService _ratingService;
		public RatingController(IRatingService ratingService) => _ratingService = ratingService;

		[HttpGet("top100")]
		public async Task<IActionResult> GetTop100([FromQuery] string? direction)
		{
			var top = await _ratingService.GetTop100Async(direction);
			return Ok(top);
		}
	}
}