namespace YouthActivityPlatform.Models
{
	public enum ConfirmMethod
	{
		manual,
		qr
	}

	public class Participant
	{
		public int Id { get; set; }
		public int UserId { get; set; }
		public int EventId { get; set; }
		public bool Confirmed { get; set; } = false;
		public DateTime? ConfirmedAt { get; set; }
		public int ScoreAwarded { get; set; } = 0;
		public ConfirmMethod ConfirmMethod { get; set; }

		// Navigation
		public User User { get; set; }
		public Event Event { get; set; }
	}
}