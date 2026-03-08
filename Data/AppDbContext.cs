using Microsoft.EntityFrameworkCore;
using JwtAuthDotnet10.Entities;

namespace JwtAuthDotnet10.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
		public DbSet<User> Users => Set<User>();
	}
}