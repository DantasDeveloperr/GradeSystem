using GradeSystem.Domain.Common;

namespace GradeSystem.Domain.Entities;

public class Turma : Entity
{
    public string Nome { get; private set; }

    public string Serie { get; private set; }

    public int AnoLetivo { get; private set; }

    public ICollection<Aluno> Alunos { get; private set; }

    public Turma(
        string nome,
        string serie,
        int anoLetivo)
    {
        Nome = nome;
        Serie = serie;
        AnoLetivo = anoLetivo;

        Alunos = new List<Aluno>();
    }
}