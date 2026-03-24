namespace YouthActivityPlatform.Models
{
	public class Review
	{
		public int Id { get; set; }
		public int AuthorId { get; set; }
		public int OrganizerId { get; set; }
		public int Rating { get; set; } // 1-5
		public string Comment { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		public int EventId { get; set; }

		// Navigation
		public User Author { get; set; }
		public User Organizer { get; set; }
		public Event Event { get; set; }
	}
}