using System.ComponentModel.DataAnnotations;

namespace YouthActivityPlatform.DTOs.Auth
{
	public class RegisterRequest
	{
		[Required]
		public string Username { get; set; }

		[Required, EmailAddress]
		public string Email { get; set; }

		[Required, MinLength(6)]
		public string Password { get; set; }

		[Required]
		public string Role { get; set; } // "participant", "organizer", "observer"

		public string City { get; set; }
	}
}