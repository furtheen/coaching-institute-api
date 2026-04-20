using CoachingInstitute.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CoachingInstitute.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Course>()
            .Property(c => c.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Course>().HasData(
            new Course
            {
                Id = 1,
                Name = "Full Stack Development",
                Description = "Learn front-end and back-end development with modern tools.",
                Price = 24999,
                Duration = "6 Months",
                Technologies = "C#, ASP.NET Core, Angular, SQL Server",
                SeatsAvailable = 40
            },
            new Course
            {
                Id = 2,
                Name = "Artificial Intelligence",
                Description = "Comprehensive AI course including ML and deep learning fundamentals.",
                Price = 29999,
                Duration = "5 Months",
                Technologies = "Python, TensorFlow, Scikit-learn",
                SeatsAvailable = 35
            },
            new Course
            {
                Id = 3,
                Name = "Cybersecurity",
                Description = "Understand network security, ethical hacking, and defense practices.",
                Price = 27999,
                Duration = "4 Months",
                Technologies = "Kali Linux, Wireshark, OWASP",
                SeatsAvailable = 30
            },
            new Course
            {
                Id = 4,
                Name = "Data Science",
                Description = "Master data analysis, visualization, and predictive modeling.",
                Price = 28999,
                Duration = "5 Months",
                Technologies = "Python, Pandas, Power BI, SQL",
                SeatsAvailable = 45
            }
        );
    }
}
