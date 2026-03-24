using Microsoft.EntityFrameworkCore;
using YouthActivityPlatform.Data;
using YouthActivityPlatform.DTOs.Auth;
using YouthActivityPlatform.DTOs.Profile;

namespace YouthActivityPlatform.Services
{
	public class ProfileService : IProfileService
	{
		private readonly AppDbContext _context;

		public ProfileService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<UserProfileDto> GetUserProfileAsync(int userId)
		{
			var user = await _context.Users
				.FirstOrDefaultAsync(u => u.Id == userId);
			if (user == null) throw new Exception("User not found");

			// Ранг: количество пользователей с бОльшим счётом + 1
			int rank = await _context.Users.CountAsync(u => u.TotalScore > user.TotalScore) + 1;

			// Участия
			var participations = await _context.Participants
				.Where(p => p.UserId == userId && p.Confirmed)
				.Include(p => p.Event)
				.OrderByDescending(p => p.Event.EventDate)
				.Select(p => new EventParticipationDto
				{
					EventId = p.Event.Id,
					Title = p.Event.Title,
					EventDate = p.Event.EventDate,
					ScoreAwarded = p.ScoreAwarded
				})
				.ToListAsync();

			// Прогноз
			var forecast = GetForecast(user.TotalScore);

			return new UserProfileDto
			{
				User = new UserDto
				{
					Id = user.Id,
					Username = user.Username,
					Email = user.Email,
					Role = user.Role.ToString(),
					TotalScore = user.TotalScore,
					City = user.City
				},
				Rank = rank,
				ParticipatedEvents = participations,
				Forecast = forecast
			};
		}

		public async Task<OrganizerProfileDto> GetOrganizerProfileAsync(int organizerId)
		{
			var organizer = await _context.Users
				.FirstOrDefaultAsync(u => u.Id == organizerId && u.Role == Models.UserRole.organizer);
			if (organizer == null) throw new Exception("Organizer not found");

			var eventsCount = await _context.Events.CountAsync(e => e.OrganizerId == organizerId);
			var avgRating = await _context.Reviews
				.Where(r => r.OrganizerId == organizerId)
				.AverageAsync(r => (double?)r.Rating) ?? 0;

			return new OrganizerProfileDto
			{
				User = new UserDto
				{
					Id = organizer.Id,
					Username = organizer.Username,
					Email = organizer.Email,
					Role = organizer.Role.ToString(),
					TotalScore = organizer.TotalScore,
					City = organizer.City
				},
				EventsCount = eventsCount,
				CommonPrizes = new List<string> { "Сертификаты", "Мерч" }, // заглушка
				TrustRating = (float)avgRating
			};
		}

		private ForecastDto GetForecast(int score)
		{
			string currentLevel;
			string nextLevel;
			int needed;

			if (score < 200)
			{
				currentLevel = "Кандидат";
				nextLevel = "Резервист";
				needed = 200 - score;
			}
			else if (score < 400)
			{
				currentLevel = "Резервист";
				nextLevel = "Лидер";
				needed = 400 - score;
			}
			else
			{
				currentLevel = "Лидер";
				nextLevel = "Высший уровень";
				needed = 0;
			}

			return new ForecastDto
			{
				CurrentLevel = currentLevel,
				NextLevel = nextLevel,
				ScoreNeeded = needed
			};
		}
	}
}