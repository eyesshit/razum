namespace YouthActivityPlatform.DTOs.Profile
{
	public class EventParticipationDto
	{
		public int EventId { get; set; }
		public string Title { get; set; }
		public DateTime EventDate { get; set; }
		public int ScoreAwarded { get; set; }
	}
}