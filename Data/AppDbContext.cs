using ApplicantsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ApplicantsApi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Applicant> Applicants { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
    }
}
