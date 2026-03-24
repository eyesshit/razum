using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YouthActivityPlatform.Services;

namespace YouthActivityPlatform.Controllers
{
	[ApiController]
	[Route("api/inspector")]
	[Authorize(Roles = "observer")]
	public class InspectorController : ControllerBase
	{
		private readonly IInspectorService _inspectorService;
		public InspectorController(IInspectorService inspectorService) => _inspectorService = inspectorService;

		[HttpGet]
		public async Task<IActionResult> GetCandidates(
			[FromQuery] string? direction,
			[FromQuery] string? city,
			[FromQuery] int? minEvents,
			[FromQuery] int? minScore)
		{
			var candidates = await _inspectorService.GetCandidatesAsync(direction, city, minEvents, minScore);
			return Ok(candidates);
		}

		[HttpGet("{userId}/report")]
		public async Task<IActionResult> GetReport(int userId)
		{
			var pdfBytes = await _inspectorService.GenerateCandidateReportAsync(userId);
			return File(pdfBytes, "application/pdf", $"report_{userId}.pdf");
		}
	}
}