using GradeSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeSystem.Persistence.Configurations;

public class DisciplinaConfiguration : IEntityTypeConfiguration<Disciplina>
{
    public void Configure(EntityTypeBuilder<Disciplina> builder)
    {
        builder.ToTable("Disciplinas");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.Professor)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasMany(d => d.Notas)
            .WithOne(n => n.Disciplina)
            .HasForeignKey(n => n.DisciplinaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}