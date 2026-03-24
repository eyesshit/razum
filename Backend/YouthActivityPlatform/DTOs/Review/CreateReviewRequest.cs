using System.ComponentModel.DataAnnotations;

namespace YouthActivityPlatform.DTOs.Review
{
	public class CreateReviewRequest
	{
		[Range(1, 5)]
		public int Rating { get; set; }

		public string Comment { get; set; }

		public int EventId { get; set; }
	}
}