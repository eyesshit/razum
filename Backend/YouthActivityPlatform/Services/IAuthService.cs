using YouthActivityPlatform.DTOs.Auth;
using YouthActivityPlatform.Models;

namespace YouthActivityPlatform.Services
{
	public interface IAuthService
	{
		Task<User> RegisterAsync(RegisterRequest request);
		Task<User> LoginAsync(LoginRequest request);
	}
}