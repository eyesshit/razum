using Microsoft.EntityFrameworkCore;
using YouthActivityPlatform.Data;
using YouthActivityPlatform.DTOs.Rating;

namespace YouthActivityPlatform.Services
{
	public class RatingService : IRatingService
	{
		private readonly AppDbContext _context;

		public RatingService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<RatingEntryDto>> GetTop100Async(string? direction)
		{
			// Если нужно фильтровать по направлению, нужно учитывать мероприятия участника
			// Для простоты возвращаем всех, но с направлением пока не фильтруем
			var users = await _context.Users
				.OrderByDescending(u => u.TotalScore)
				.Take(100)
				.ToListAsync();

			int rank = 1;
			var result = new List<RatingEntryDto>();
			foreach (var user in users)
			{
				result.Add(new RatingEntryDto
				{
					UserId = user.Id,
					Username = user.Username,
					TotalScore = user.TotalScore,
					Rank = rank++
				});
			}
			return result;
		}
	}
}