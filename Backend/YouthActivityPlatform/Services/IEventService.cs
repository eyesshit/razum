using YouthActivityPlatform.DTOs.Event;
using YouthActivityPlatform.Models;

namespace YouthActivityPlatform.Services
{
	public interface IEventService
	{
		Task<EventDto> CreateEventAsync(CreateEventRequest request, int organizerId);
		Task<IEnumerable<EventDto>> GetAllEventsAsync(string? direction, string? status);
		Task<EventDto> GetEventByIdAsync(int id);
		Task UpdateEventAsync(int id, UpdateEventRequest request);
		Task DeleteEventAsync(int id);
		Task<string> GenerateQrCodeForEvent(int eventId);
		Task<Participant> ParticipateAsync(int userId, int eventId);
		Task ConfirmParticipationAsync(int participationId, ConfirmMethod method);
	}
}