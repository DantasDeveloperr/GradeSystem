using GradeSystem.Domain.Common;
using GradeSystem.Domain.Enums;
using GradeSystem.Domain.Exceptions;

namespace GradeSystem.Domain.Entities;

public class Nota : Entity
{
    public decimal Valor { get; private set; }

    public TipoAvaliacao TipoAvaliacao { get; private set; }

    public DateTime DataLancamento { get; private set; }

    public Guid AlunoId { get; private set; }

    public Guid DisciplinaId { get; private set; }

    public Aluno Aluno { get; private set; } = null!;

    public Disciplina Disciplina { get; private set; } = null!;

    public Nota(
        decimal valor,
        TipoAvaliacao tipoAvaliacao,
        Guid alunoId,
        Guid disciplinaId)
    {
        if (valor < 0 || valor > 10)
            throw new DomainException("A nota deve estar entre 0 e 10.");

        Valor = valor;
        TipoAvaliacao = tipoAvaliacao;
        DataLancamento = DateTime.UtcNow;
        AlunoId = alunoId;
        DisciplinaId = disciplinaId;
    }

    public void AlterarValor(decimal novoValor)
    {
        if (novoValor < 0 || novoValor > 10)
            throw new DomainException("A nota deve estar entre 0 e 10.");

        Valor = novoValor;
    }
}