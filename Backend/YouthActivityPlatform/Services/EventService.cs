using Microsoft.EntityFrameworkCore;
using YouthActivityPlatform.Data;
using YouthActivityPlatform.DTOs.Event;
using YouthActivityPlatform.Models;

namespace YouthActivityPlatform.Services
{
	public class EventService : IEventService
	{
		private readonly AppDbContext _context;

		public EventService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<EventDto> CreateEventAsync(CreateEventRequest request, int organizerId)
		{
			var ev = new Event
			{
				Title = request.Title,
				Description = request.Description,
				EventDate = request.EventDate,
				OrganizerId = organizerId,
				BaseScore = request.BaseScore,
				DifficultyCoeff = request.DifficultyCoeff,
				Direction = request.Direction,
				Status = EventStatus.upcoming
			};
			_context.Events.Add(ev);
			await _context.SaveChangesAsync();
			return await MapToDto(ev);
		}

		public async Task<IEnumerable<EventDto>> GetAllEventsAsync(string? direction, string? status)
		{
			var query = _context.Events.Include(e => e.Organizer).AsQueryable();
			if (!string.IsNullOrEmpty(direction))
				query = query.Where(e => e.Direction == direction);
			if (!string.IsNullOrEmpty(status) && Enum.TryParse<EventStatus>(status, true, out var statusEnum))
				query = query.Where(e => e.Status == statusEnum);

			var events = await query.ToListAsync();
			return events.Select(e => MapToDto(e).Result); // синхронно для простоты
		}

		public async Task<EventDto> GetEventByIdAsync(int id)
		{
			var ev = await _context.Events.Include(e => e.Organizer).FirstOrDefaultAsync(e => e.Id == id);
			if (ev == null) throw new Exception("Event not found");
			return await MapToDto(ev);
		}

		public async Task UpdateEventAsync(int id, UpdateEventRequest request)
		{
			var ev = await _context.Events.FindAsync(id);
			if (ev == null) throw new Exception("Event not found");

			if (request.Title != null) ev.Title = request.Title;
			if (request.Description != null) ev.Description = request.Description;
			if (request.EventDate.HasValue) ev.EventDate = request.EventDate.Value;
			if (request.BaseScore.HasValue) ev.BaseScore = request.BaseScore.Value;
			if (request.DifficultyCoeff.HasValue) ev.DifficultyCoeff = request.DifficultyCoeff.Value;
			if (request.Direction != null) ev.Direction = request.Direction;
			if (request.Status != null && Enum.TryParse<EventStatus>(request.Status, true, out var status))
				ev.Status = status;

			await _context.SaveChangesAsync();
		}

		public async Task DeleteEventAsync(int id)
		{
			var ev = await _context.Events.FindAsync(id);
			if (ev != null)
			{
				_context.Events.Remove(ev);
				await _context.SaveChangesAsync();
			}
		}

		public async Task<string> GenerateQrCodeForEvent(int eventId)
		{
			// Возвращаем строку, которую фронт может превратить в QR-код
			return $"event:{eventId}:{Guid.NewGuid()}";
		}

		public async Task<Participant> ParticipateAsync(int userId, int eventId)
		{
			// Проверка, не участвует ли уже
			var existing = await _context.Participants
				.FirstOrDefaultAsync(p => p.UserId == userId && p.EventId == eventId);
			if (existing != null) throw new Exception("Already participated");

			var participant = new Participant
			{
				UserId = userId,
				EventId = eventId,
				Confirmed = false
			};
			_context.Participants.Add(participant);
			await _context.SaveChangesAsync();
			return participant;
		}

		public async Task ConfirmParticipationAsync(int participationId, ConfirmMethod method)
		{
			var participation = await _context.Participants
				.Include(p => p.Event)
				.FirstOrDefaultAsync(p => p.Id == participationId);
			if (participation == null) throw new Exception("Participation not found");

			if (participation.Confirmed) throw new Exception("Already confirmed");

			participation.Confirmed = true;
			participation.ConfirmedAt = DateTime.UtcNow;
			participation.ConfirmMethod = method;

			// Начисление баллов
			var score = (int)(participation.Event.BaseScore * participation.Event.DifficultyCoeff);
			participation.ScoreAwarded = score;

			// Обновляем общий счёт пользователя
			var user = await _context.Users.FindAsync(participation.UserId);
			if (user != null)
			{
				user.TotalScore += score;
			}

			await _context.SaveChangesAsync();
		}

		private async Task<EventDto> MapToDto(Event ev)
		{
			return new EventDto
			{
				Id = ev.Id,
				Title = ev.Title,
				Description = ev.Description,
				EventDate = ev.EventDate,
				OrganizerId = ev.OrganizerId,
				OrganizerName = ev.Organizer?.Username ?? (await _context.Users.FindAsync(ev.OrganizerId))?.Username,
				BaseScore = ev.BaseScore,
				DifficultyCoeff = ev.DifficultyCoeff,
				Direction = ev.Direction,
				Status = ev.Status.ToString()
			};
		}
	}
}