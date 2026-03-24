namespace YouthActivityPlatform.DTOs.Event
{
	public class EventDto
	{
		public int Id { get; set; }
		public string Title { get; set; }
		public string Description { get; set; }
		public DateTime EventDate { get; set; }
		public int OrganizerId { get; set; }
		public string OrganizerName { get; set; }
		public int BaseScore { get; set; }
		public float DifficultyCoeff { get; set; }
		public string Direction { get; set; }
		public string Status { get; set; }
	}
}