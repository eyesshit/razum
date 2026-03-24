using YouthActivityPlatform.DTOs.Profile;

namespace YouthActivityPlatform.DTOs.Inspector
{
	public class InspectorCandidateDto
	{
		public int UserId { get; set; }
		public string Username { get; set; }
		public string City { get; set; }
		public string Direction { get; set; }
		public int TotalScore { get; set; }
		public int EventsCount { get; set; }
		public int Rank { get; set; }
		public ForecastDto Forecast { get; set; }
	}
}