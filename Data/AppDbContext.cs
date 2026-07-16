using Microsoft.EntityFrameworkCore;
using SafetyManagementSystem.Models;

namespace SafetyManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<HazardReport> HazardReports { get; set; }
    }
}
