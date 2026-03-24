using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.ComponentModel.DataAnnotations;

namespace YouthActivityPlatform.Models
{
	public enum EventStatus
	{
		upcoming,
		active,
		finished
	}

	public class Event
	{
		public int Id { get; set; }
		[Required, MaxLength(200)]
		public string Title { get; set; }
		public string Description { get; set; }
		public DateTime EventDate { get; set; }
		public int OrganizerId { get; set; }
		public int BaseScore { get; set; }
		public float DifficultyCoeff { get; set; } = 1.0f;
		[MaxLength(50)]
		public string Direction { get; set; } // IT, Социальное проектирование, Медиа
		public EventStatus Status { get; set; }

		// Navigation
		public User Organizer { get; set; }
		public ICollection<Participant> Participants { get; set; }
		public ICollection<Review> Reviews { get; set; }
	}
}