using Microsoft.EntityFrameworkCore;
using YouthActivityPlatform.Data;
using YouthActivityPlatform.DTOs.Auth;
using YouthActivityPlatform.Models;

namespace YouthActivityPlatform.Services
{
	public class AuthService : IAuthService
	{
		private readonly AppDbContext _context;

		public AuthService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<User> RegisterAsync(RegisterRequest request)
		{
			if (await _context.Users.AnyAsync(u => u.Email == request.Email))
				throw new Exception("Email already registered");

			var user = new User
			{
				Username = request.Username,
				Email = request.Email,
				PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
				Role = Enum.Parse<UserRole>(request.Role, true),
				City = request.City,
				TotalScore = 0
			};

			_context.Users.Add(user);
			await _context.SaveChangesAsync();
			return user;
		}

		public async Task<User> LoginAsync(LoginRequest request)
		{
			var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
			if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
				throw new Exception("Invalid email or password");

			return user;
		}
	}
}