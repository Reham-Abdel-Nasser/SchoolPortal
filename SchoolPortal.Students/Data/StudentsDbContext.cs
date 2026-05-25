using Microsoft.EntityFrameworkCore;
using SchoolPortal.Students.Models;

namespace SchoolPortal.Students.Data;

public class StudentsDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StudentsDbContext).Assembly);
    }
}
