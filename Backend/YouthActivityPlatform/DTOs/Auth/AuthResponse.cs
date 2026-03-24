namespace YouthActivityPlatform.DTOs.Auth
{
	public class AuthResponse
	{
		public string Token { get; set; }
		public UserDto User { get; set; }
	}

	public class UserDto
	{
		public int Id { get; set; }
		public string Username { get; set; }
		public string Email { get; set; }
		public string Role { get; set; }
		public int TotalScore { get; set; }
		public string City { get; set; }
	}
}