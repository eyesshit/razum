namespace YouthActivityPlatform.DTOs.Shared
{
	public class ErrorResponse
	{
		public bool Error => true;
		public string Message { get; set; }
		public int Code { get; set; }
	}
}