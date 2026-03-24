using YouthActivityPlatform.DTOs.Auth;

namespace YouthActivityPlatform.DTOs.Profile
{
	public class UserProfileDto
	{
		public UserDto User { get; set; }
		public int Rank { get; set; }
		public List<EventParticipationDto> ParticipatedEvents { get; set; }
		public ForecastDto Forecast { get; set; }
	}
}