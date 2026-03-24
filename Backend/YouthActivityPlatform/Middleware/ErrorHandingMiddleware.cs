using System.Text.Json;
using YouthActivityPlatform.DTOs.Shared;

namespace YouthActivityPlatform.Middleware
{
	public class ErrorHandlingMiddleware
	{
		private readonly RequestDelegate _next;
		public ErrorHandlingMiddleware(RequestDelegate next) => _next = next;

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (Exception ex)
			{
				await HandleExceptionAsync(context, ex);
			}
		}

		private static Task HandleExceptionAsync(HttpContext context, Exception exception)
		{
			var response = new ErrorResponse
			{
				Message = exception.Message,
				Code = StatusCodes.Status500InternalServerError
			};
			context.Response.ContentType = "application/json";
			context.Response.StatusCode = StatusCodes.Status500InternalServerError;
			return context.Response.WriteAsync(JsonSerializer.Serialize(response));
		}
	}
}