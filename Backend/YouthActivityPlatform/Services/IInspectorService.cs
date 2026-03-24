using YouthActivityPlatform.DTOs.Inspector;

namespace YouthActivityPlatform.Services
{
	public interface IInspectorService
	{
		Task<IEnumerable<InspectorCandidateDto>> GetCandidatesAsync(string? direction, string? city, int? minEvents, int? minScore);
		Task<byte[]> GenerateCandidateReportAsync(int userId);
	}
}