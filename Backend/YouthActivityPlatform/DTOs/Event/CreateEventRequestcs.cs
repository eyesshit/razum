using System.ComponentModel.DataAnnotations;

namespace YouthActivityPlatform.DTOs.Event
{
	public class CreateEventRequest
	{
		[Required]
		public string Title { get; set; }

		public string Description { get; set; }

		[Required]
		public DateTime EventDate { get; set; }

		[Required]
		public int BaseScore { get; set; }

		public float DifficultyCoeff { get; set; } = 1.0f;

		[Required]
		public string Direction { get; set; } // IT, Социальное проектирование, Медиа
	}
}