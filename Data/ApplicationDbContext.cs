using Crud2Operation.Models;
using Microsoft.EntityFrameworkCore;

namespace Crud2Operation.Data
{
	public class ApplicationDbContext:DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options) { }
		 
		public DbSet<Student> Students { get; set; }
	}
}
