using YouthActivityPlatform.Data;
using YouthActivityPlatform.Models;

namespace YouthActivityPlatform.Repositories
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly AppDbContext _context;
		public IRepository<User> Users { get; }
		public IRepository<Event> Events { get; }
		public IRepository<Participant> Participants { get; }
		public IRepository<Review> Reviews { get; }

		public UnitOfWork(AppDbContext context)
		{
			_context = context;
			Users = new Repository<User>(_context);
			Events = new Repository<Event>(_context);
			Participants = new Repository<Participant>(_context);
			Reviews = new Repository<Review>(_context);
		}

		public async Task CompleteAsync() => await _context.SaveChangesAsync();
		public void Dispose() => _context.Dispose();
	}
}
