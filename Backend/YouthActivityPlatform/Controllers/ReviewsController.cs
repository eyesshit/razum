using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YouthActivityPlatform.DTOs.Review;
using YouthActivityPlatform.DTOs.Shared;
using YouthActivityPlatform.Services;

namespace YouthActivityPlatform.Controllers
{
	[ApiController]
	[Route("api/organizers/{organizerId}/reviews")]
	[Authorize]
	public class ReviewsController : ControllerBase
	{
		private readonly IReviewService _reviewService;
		public ReviewsController(IReviewService reviewService) => _reviewService = reviewService;

		[HttpPost]
		public async Task<IActionResult> AddReview(int organizerId, CreateReviewRequest request)
		{
			try
			{
				var authorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
				await _reviewService.AddReviewAsync(authorId, organizerId, request);
				return Ok(new { success = true });
			}
			catch (Exception ex)
			{
				return BadRequest(new ErrorResponse { Message = ex.Message, Code = 400 });
			}
		}
	}
}