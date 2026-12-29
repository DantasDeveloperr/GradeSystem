using GradeSystem.Domain.Common;
using GradeSystem.Domain.Exceptions;

namespace GradeSystem.Domain.Entities;

public class Turma : Entity
{
    public string Nome { get; private set; }

    public string Serie { get; private set; }

    public int AnoLetivo { get; private set; }

    public ICollection<Aluno> Alunos { get; private set; } = null!;

    public Turma(
        string nome,
        string serie,
        int anoLetivo)
    {
        ValidarDados(nome, serie, anoLetivo);

        Nome = nome.Trim();
        Serie = serie.Trim();
        AnoLetivo = anoLetivo;

        Alunos = new List<Aluno>();
    }

    public void AtualizarDados(
        string nome,
        string serie,
        int anoLetivo)
    {
        ValidarDados(nome, serie, anoLetivo);

        Nome = nome.Trim();
        Serie = serie.Trim();
        AnoLetivo = anoLetivo;

        SetUpdatedAt();
    }

    private static void ValidarDados(
        string nome,
        string serie,
        int anoLetivo)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome da turma é obrigatório.");

        if (nome.Trim().Length > 100)
            throw new DomainException("O nome da turma deve ter no máximo 100 caracteres.");

        if (string.IsNullOrWhiteSpace(serie))
            throw new DomainException("A série da turma é obrigatória.");

        if (serie.Trim().Length > 50)
            throw new DomainException("A série deve ter no máximo 50 caracteres.");

        if (anoLetivo < 2000 || anoLetivo > 2100)
            throw new DomainException("O ano letivo deve estar entre 2000 e 2100.");
    }
}