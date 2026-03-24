using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YouthActivityPlatform.Models
{
	public enum UserRole
	{
		participant,
		organizer,
		observer
	}

	public class User
	{
		[Key]
		public int Id { get; set; }
		[Required, MaxLength(50)]
		public string Username { get; set; }
		[Required, MaxLength(100)]
		public string Email { get; set; }
		[Required]
		public string PasswordHash { get; set; }
		public UserRole Role { get; set; }
		public int TotalScore { get; set; } = 0;
		[MaxLength(100)]
		public string City { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		// Navigation properties
		public ICollection<Event> OrganizedEvents { get; set; }
		public ICollection<Participant> Participations { get; set; }
		public ICollection<Review> ReviewsReceived { get; set; }
		public ICollection<Review> ReviewsWritten { get; set; }
	}
}