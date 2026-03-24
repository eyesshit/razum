using YouthActivityPlatform.DTOs.Profile;

namespace YouthActivityPlatform.Services
{
	public interface IProfileService
	{
		Task<UserProfileDto> GetUserProfileAsync(int userId);
		Task<OrganizerProfileDto> GetOrganizerProfileAsync(int organizerId);
	}
}