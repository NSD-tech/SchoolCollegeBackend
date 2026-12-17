using Microsoft.EntityFrameworkCore;
using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Infrastructure.Context
{
    public class SchoolCollegeDbContext : DbContext
    {
        public SchoolCollegeDbContext(
            DbContextOptions<SchoolCollegeDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Admission> Admissions { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Facility> Facilities { get; set; }
        public DbSet<Gallery> Galleries { get; set; }
        public DbSet<NewsEvent> NewsEvents { get; set; }
        public DbSet<HeroSlide> HeroSlides { get; set; }
        public DbSet<Newsletter> Newsletters { get; set; }
    }
}