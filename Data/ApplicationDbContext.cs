using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace WebApplication1.Data
{
	public class ApplicationDbContext : IdentityDbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}

		public DbSet<Guest> Guests { get; set; }
		public DbSet<Event> Events { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Guest>().HasData(
				new Guest
				{
					Id = 1,
					Name = "Anna Andersson",
					Email = "anna@example.com",
					CreatedAt = new DateTime(2026, 1, 1, 12, 0, 0)
				},
				new Guest
				{
					Id = 2,
					Name = "Erik Larsson",
					Email = "erik@example.com",
					CreatedAt = new DateTime(2026, 1, 2, 12, 0, 0)
				});

			modelBuilder.Entity<Event>().HasData(
				new Event
				{
					Id = 1,
					Title = "Emma and Lucas' Wedding",
					Date = "15 June 2026",
					Time = "15:00",
					Location = "Malmo Garden Hall, Malmo"
				});
		}
	}
}
