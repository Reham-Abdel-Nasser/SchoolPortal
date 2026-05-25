// ═══════════════════════════════════════════════════════════════
// Grade DbContext — EF Core Database Context
// ═══════════════════════════════════════════════════════════════
// Manages the Grade entity set under the "Grades" schema. Applies
// GradeConfiguration and any other IEntityTypeConfiguration found
// in this assembly.
// ═══════════════════════════════════════════════════════════════

using Microsoft.EntityFrameworkCore;
using SchoolPortal.Grades.Models;

namespace SchoolPortal.Grades.Data;

public class GradesDbContext(DbContextOptions<GradesDbContext> options) : DbContext(options)
{
    public DbSet<Grade> Grades { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GradesDbContext).Assembly);
    }
}