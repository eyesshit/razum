using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using YouthActivityPlatform.Data;
using YouthActivityPlatform.Middleware;
using YouthActivityPlatform.Services;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Настройка CORS
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAll", policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyMethod()
			  .AllowAnyHeader();
	});
});

// Добавление контроллеров
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo
	{
		Title = "Youth Activity Platform API",
		Version = "v1",
		Description = "API для учёта активности участников и формирования рейтинга"
	});
});

// База данных
builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрация сервисов
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IRatingService, RatingService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IInspectorService, InspectorService>();

// Фиктивная аутентификация для разработки
builder.Services.AddAuthentication(options =>
{
	options.DefaultAuthenticateScheme = "Fake";
	options.DefaultChallengeScheme = "Fake";
})
.AddScheme<AuthenticationSchemeOptions, FakeAuthenticationHandler>("Fake", null);

var app = builder.Build();

// Настройка конвейера
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI(c =>
	{
		c.SwaggerEndpoint("/swagger/v1/swagger.json", "Youth Activity Platform API v1");
		c.RoutePrefix = "swagger";
		c.DisplayRequestDuration();
		c.EnableTryItOutByDefault();
	});
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();