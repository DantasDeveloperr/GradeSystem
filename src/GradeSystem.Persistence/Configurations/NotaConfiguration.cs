using GradeSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeSystem.Persistence.Configurations;

public class NotaConfiguration : IEntityTypeConfiguration<Nota>
{
    public void Configure(EntityTypeBuilder<Nota> builder)
    {
        builder.ToTable("Notas");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Valor)
            .IsRequired()
            .HasPrecision(4, 2);

        builder.Property(n => n.TipoAvaliacao)
            .IsRequired();

        builder.Property(n => n.DataLancamento)
            .IsRequired();

        builder.HasOne(n => n.Aluno)
            .WithMany(a => a.Notas)
            .HasForeignKey(n => n.AlunoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(n => n.Disciplina)
            .WithMany(d => d.Notas)
            .HasForeignKey(n => n.DisciplinaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(n => new
        {
            n.AlunoId,
            n.DisciplinaId,
            n.TipoAvaliacao
        })
        .IsUnique();
    }
}