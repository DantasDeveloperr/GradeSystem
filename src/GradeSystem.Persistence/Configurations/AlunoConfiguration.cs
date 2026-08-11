using GradeSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeSystem.Persistence.Configurations;

public class AlunoConfiguration : IEntityTypeConfiguration<Aluno>
{
    public void Configure(EntityTypeBuilder<Aluno> builder)
    {
        builder.ToTable("Alunos");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Matricula)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.Nome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(a => a.Telefone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.DataNascimento)
            .IsRequired();

        builder.HasIndex(a => a.Matricula)
            .IsUnique();

        builder.HasOne(a => a.Turma)
            .WithMany(t => t.Alunos)
            .HasForeignKey(a => a.TurmaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.Notas)
            .WithOne(n => n.Aluno)
            .HasForeignKey(n => n.AlunoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}