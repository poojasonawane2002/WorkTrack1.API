
using Microsoft.EntityFrameworkCore;
using WorkTrack.API.Models;

namespace WorkTrack.API.Data
{
    public class WorkTrackDbContext : DbContext
    {
        public WorkTrackDbContext(
            DbContextOptions<WorkTrackDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }

       
    }
}
