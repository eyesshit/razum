using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using YouthActivityPlatform.Models;

namespace YouthActivityPlatform.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<User> Users { get; set; }
		public DbSet<Event> Events { get; set; }
		public DbSet<Participant> Participants { get; set; }
		public DbSet<Review> Reviews { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Уникальный email
			modelBuilder.Entity<User>()
				.HasIndex(u => u.Email)
				.IsUnique();

			// Составной уникальный индекс для участия (один участник на одно мероприятие)
			modelBuilder.Entity<Participant>()
				.HasIndex(p => new { p.UserId, p.EventId })
				.IsUnique();

			// Связи
			modelBuilder.Entity<Event>()
				.HasOne(e => e.Organizer)
				.WithMany(u => u.OrganizedEvents)
				.HasForeignKey(e => e.OrganizerId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Participant>()
				.HasOne(p => p.User)
				.WithMany(u => u.Participations)
				.HasForeignKey(p => p.UserId);

			modelBuilder.Entity<Participant>()
				.HasOne(p => p.Event)
				.WithMany(e => e.Participants)
				.HasForeignKey(p => p.EventId);

			modelBuilder.Entity<Review>()
				.HasOne(r => r.Author)
				.WithMany(u => u.ReviewsWritten)
				.HasForeignKey(r => r.AuthorId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Review>()
				.HasOne(r => r.Organizer)
				.WithMany(u => u.ReviewsReceived)
				.HasForeignKey(r => r.OrganizerId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}