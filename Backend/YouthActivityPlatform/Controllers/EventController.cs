using Microsoft.AspNetCore.Mvc;
using YouthActivityPlatform.DTOs.Event;
using YouthActivityPlatform.DTOs.Shared;
using YouthActivityPlatform.Services;

namespace YouthActivityPlatform.Controllers
{
	[ApiController]
	[Route("api/events")]
	public class EventsController : ControllerBase
	{
		private readonly IEventService _eventService;
		public EventsController(IEventService eventService) => _eventService = eventService;

		private (string role, int? userId) GetUserFromHeaders()
		{
			var role = Request.Headers["X-User-Role"].FirstOrDefault();
			var userIdStr = Request.Headers["X-User-Id"].FirstOrDefault();
			int? userId = null;
			if (int.TryParse(userIdStr, out int id))
				userId = id;
			return (role, userId);
		}

		[HttpGet]
		public async Task<IActionResult> GetAll([FromQuery] string? direction, [FromQuery] string? status)
		{
			var events = await _eventService.GetAllEventsAsync(direction, status);
			return Ok(events);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var ev = await _eventService.GetEventByIdAsync(id);
				return Ok(ev);
			}
			catch (Exception ex)
			{
				return NotFound(new ErrorResponse { Message = ex.Message, Code = 404 });
			}
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateEventRequest request)
		{
			var (role, userId) = GetUserFromHeaders();
			if (role != "organizer" || !userId.HasValue)
				return Forbid();

			var ev = await _eventService.CreateEventAsync(request, userId.Value);
			return CreatedAtAction(nameof(GetById), new { id = ev.Id }, ev);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, UpdateEventRequest request)
		{
			var (role, _) = GetUserFromHeaders();
			if (role != "organizer")
				return Forbid();

			await _eventService.UpdateEventAsync(id, request);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			var (role, _) = GetUserFromHeaders();
			if (role != "organizer")
				return Forbid();

			await _eventService.DeleteEventAsync(id);
			return NoContent();
		}

		[HttpPost("{id}/participate")]
		public async Task<IActionResult> Participate(int id)
		{
			var (role, userId) = GetUserFromHeaders();
			if (role != "participant" || !userId.HasValue)
				return Forbid();

			var participation = await _eventService.ParticipateAsync(userId.Value, id);
			return Ok(new { message = "Заявка на участие подана", participationId = participation.Id });
		}

		[HttpPost("{id}/confirm")]
		public async Task<IActionResult> ConfirmParticipation(int id, ConfirmParticipationRequest request)
		{
			var (role, _) = GetUserFromHeaders();
			if (role != "organizer")
				return Forbid();

			await _eventService.ConfirmParticipationAsync(request.ParticipationId, request.Method);
			return Ok(new { success = true });
		}

		[HttpPost("{id}/qr")]
		public async Task<IActionResult> GenerateQr(int id)
		{
			var (role, _) = GetUserFromHeaders();
			if (role != "organizer")
				return Forbid();

			var qrData = await _eventService.GenerateQrCodeForEvent(id);
			return Ok(new { qrCode = qrData });
		}
	}
}