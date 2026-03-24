using YouthActivityPlatform.DTOs.Rating;

namespace YouthActivityPlatform.Services
{
	public interface IRatingService
	{
		Task<IEnumerable<RatingEntryDto>> GetTop100Async(string? direction);
	}
}