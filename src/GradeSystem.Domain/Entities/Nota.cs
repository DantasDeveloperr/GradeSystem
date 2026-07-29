using GradeSystem.Domain.Common;

namespace GradeSystem.Domain.Entities;

public class Nota : Entity
{
    public decimal Valor { get; private set; }

    public Guid AlunoId { get; private set; }

    public Guid DisciplinaId { get; private set; }

    public Aluno Aluno { get; private set; }

    public Disciplina Disciplina { get; private set; }

    public Nota(
        decimal valor,
        Guid alunoId,
        Guid disciplinaId)
    {
        Valor = valor;
        AlunoId = alunoId;
        DisciplinaId = disciplinaId;
    }
}