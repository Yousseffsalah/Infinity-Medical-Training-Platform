using System.Data.Entity;
using Infinity_Edu.Models;

namespace infinity_Edu_Framework_
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
            : base("ApplicationDbContext") 
        {
        }

        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<CareerApplication> CareerApplications { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}