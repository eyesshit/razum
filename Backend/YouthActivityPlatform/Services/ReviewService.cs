using Microsoft.EntityFrameworkCore;
using YouthActivityPlatform.Data;
using YouthActivityPlatform.DTOs.Review;
using YouthActivityPlatform.Models;

namespace YouthActivityPlatform.Services
{
	public class ReviewService : IReviewService
	{
		private readonly AppDbContext _context;

		public ReviewService(AppDbContext context)
		{
			_context = context;
		}

		public async Task AddReviewAsync(int authorId, int organizerId, CreateReviewRequest request)
		{
			// Проверка, что автор участвовал в этом мероприятии, которое завершено
			var participation = await _context.Participants
				.FirstOrDefaultAsync(p => p.UserId == authorId && p.EventId == request.EventId && p.Confirmed);
			if (participation == null)
				throw new Exception("Вы не участвовали в этом мероприятии или оно не подтверждено");

			var ev = await _context.Events.FindAsync(request.EventId);
			if (ev == null || ev.Status != EventStatus.finished)
				throw new Exception("Мероприятие ещё не завершено");

			// Проверка, что организатор действительно организатор этого мероприятия
			if (ev.OrganizerId != organizerId)
				throw new Exception("Организатор не соответствует мероприятию");

			var review = new Review
			{
				AuthorId = authorId,
				OrganizerId = organizerId,
				Rating = request.Rating,
				Comment = request.Comment,
				EventId = request.EventId
			};

			_context.Reviews.Add(review);
			await _context.SaveChangesAsync();
		}
	}
}