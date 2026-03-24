using YouthActivityPlatform.Models;

namespace YouthActivityPlatform.DTOs.Event
{
	public class ConfirmParticipationRequest
	{
		public int ParticipationId { get; set; }
		public ConfirmMethod Method { get; set; }
	}
}