using YouthActivityPlatform.DTOs.Auth;

namespace YouthActivityPlatform.DTOs.Profile
{
	public class OrganizerProfileDto
	{
		public UserDto User { get; set; }
		public int EventsCount { get; set; }
		public List<string> CommonPrizes { get; set; } // для демо можно заглушку
		public float TrustRating { get; set; } // средний рейтинг из отзывов
	}
}