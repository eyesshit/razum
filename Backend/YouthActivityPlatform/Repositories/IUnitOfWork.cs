using YouthActivityPlatform.Models;

namespace YouthActivityPlatform.Repositories
{
	public interface IUnitOfWork : IDisposable
	{
		IRepository<User> Users { get; }
		IRepository<Event> Events { get; }
		IRepository<Participant> Participants { get; }
		IRepository<Review> Reviews { get; }
		Task CompleteAsync();
	}
}
