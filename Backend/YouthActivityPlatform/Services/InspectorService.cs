using Microsoft.EntityFrameworkCore;
using YouthActivityPlatform.Data;
using YouthActivityPlatform.DTOs.Inspector;
using YouthActivityPlatform.DTOs.Profile;

namespace YouthActivityPlatform.Services
{
	public class InspectorService : IInspectorService
	{
		private readonly AppDbContext _context;
		private readonly IProfileService _profileService;

		public InspectorService(AppDbContext context, IProfileService profileService)
		{
			_context = context;
			_profileService = profileService;
		}

		public async Task<IEnumerable<InspectorCandidateDto>> GetCandidatesAsync(string? direction, string? city, int? minEvents, int? minScore)
		{
			var query = _context.Users.AsQueryable();

			if (!string.IsNullOrEmpty(city))
				query = query.Where(u => u.City == city);

			if (minScore.HasValue)
				query = query.Where(u => u.TotalScore >= minScore.Value);

			// Фильтр по минимальному количеству мероприятий
			if (minEvents.HasValue)
			{
				query = query.Where(u => _context.Participants.Count(p => p.UserId == u.Id && p.Confirmed) >= minEvents.Value);
			}

			var users = await query.ToListAsync();

			var result = new List<InspectorCandidateDto>();
			foreach (var user in users)
			{
				var eventsCount = await _context.Participants.CountAsync(p => p.UserId == user.Id && p.Confirmed);
				var rank = await _context.Users.CountAsync(u => u.TotalScore > user.TotalScore) + 1;

				// Направление (для демо берём направление последнего мероприятия, если есть)
				string lastDirection = null;
				var lastParticipation = await _context.Participants
					.Where(p => p.UserId == user.Id && p.Confirmed)
					.OrderByDescending(p => p.Event.EventDate)
					.Include(p => p.Event)
					.FirstOrDefaultAsync();
				if (lastParticipation != null)
					lastDirection = lastParticipation.Event.Direction;

				var forecast = GetForecast(user.TotalScore); // реализовать как в ProfileService

				result.Add(new InspectorCandidateDto
				{
					UserId = user.Id,
					Username = user.Username,
					City = user.City,
					Direction = lastDirection,
					TotalScore = user.TotalScore,
					EventsCount = eventsCount,
					Rank = rank,
					Forecast = forecast
				});
			}

			// Если указано направление, фильтруем после
			if (!string.IsNullOrEmpty(direction))
				result = result.Where(c => c.Direction == direction).ToList();

			return result;
		}

		public async Task<byte[]> GenerateCandidateReportAsync(int userId)
		{
			// Заглушка: возвращаем пустой PDF или текстовый файл
			// В реальном проекте используйте iTextSharp или QuestPDF
			var profile = await _profileService.GetUserProfileAsync(userId);
			var reportText = $"Отчёт по кандидату {profile.User.Username}\nРейтинг: {profile.User.TotalScore}\n...";
			return System.Text.Encoding.UTF8.GetBytes(reportText);
		}

		private ForecastDto GetForecast(int score)
		{
			// Аналогично ProfileService
			if (score < 200) return new ForecastDto { CurrentLevel = "Кандидат", NextLevel = "Резервист", ScoreNeeded = 200 - score };
			if (score < 400) return new ForecastDto { CurrentLevel = "Резервист", NextLevel = "Лидер", ScoreNeeded = 400 - score };
			return new ForecastDto { CurrentLevel = "Лидер", NextLevel = "Высший уровень", ScoreNeeded = 0 };
		}
	}
}