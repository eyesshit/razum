using Microsoft.AspNetCore.Mvc;
using YouthActivityPlatform.DTOs.Auth;
using YouthActivityPlatform.DTOs.Shared;
using YouthActivityPlatform.Services;

namespace YouthActivityPlatform.Controllers
{
	[ApiController]
	[Route("api/auth")]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;
		public AuthController(IAuthService authService) => _authService = authService;

		[HttpPost("register")]
		public async Task<IActionResult> Register(RegisterRequest request)
		{
			try
			{
				var user = await _authService.RegisterAsync(request);
				return Ok(new { userId = user.Id, role = user.Role.ToString() });
			}
			catch (Exception ex)
			{
				return BadRequest(new ErrorResponse { Message = ex.Message, Code = 400 });
			}
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login(LoginRequest request)
		{
			try
			{
				var user = await _authService.LoginAsync(request);
				return Ok(new { userId = user.Id, role = user.Role.ToString() });
			}
			catch (Exception ex)
			{
				return Unauthorized(new ErrorResponse { Message = ex.Message, Code = 401 });
			}
		}
	}
}