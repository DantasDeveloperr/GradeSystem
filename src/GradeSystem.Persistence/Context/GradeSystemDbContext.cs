using GradeSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GradeSystem.Persistence.Context;

public class GradeSystemDbContext : DbContext
{
    public GradeSystemDbContext(
        DbContextOptions<GradeSystemDbContext> options)
        : base(options)
    {
    }

    public DbSet<Aluno> Alunos { get; set; }

    public DbSet<Turma> Turmas { get; set; }

    public DbSet<Disciplina> Disciplinas { get; set; }

    public DbSet<Nota> Notas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(GradeSystemDbContext).Assembly);
    }
}