using YouthActivityPlatform.DTOs.Review;

namespace YouthActivityPlatform.Services
{
	public interface IReviewService
	{
		Task AddReviewAsync(int authorId, int organizerId, CreateReviewRequest request);
	}
}