using GradeSystem.Domain.Common;
using GradeSystem.Domain.Enums;

namespace GradeSystem.Domain.Entities;

public class Aluno : Entity
{
    public string Matricula { get; private set; }

    public string Nome { get; private set; }

    public DateTime DataNascimento { get; private set; }

    public string Email { get; private set; }

    public string Telefone { get; private set; }

    public Guid TurmaId { get; private set; }

    public Turma Turma { get; private set; }

    public ICollection<Nota> Notas { get; private set; }

    public Aluno(
        string matricula,
        string nome,
        DateTime dataNascimento,
        string email,
        string telefone,
        Guid turmaId)
    {
        Matricula = matricula;
        Nome = nome;
        DataNascimento = dataNascimento;
        Email = email;
        Telefone = telefone;
        TurmaId = turmaId;

        Notas = new List<Nota>();
    }

    public decimal CalcularMedia()
    {
        var notasValidas = Notas
            .Where(n =>
                n.TipoAvaliacao == TipoAvaliacao.PrimeiraUnidade ||
                n.TipoAvaliacao == TipoAvaliacao.SegundaUnidade ||
                n.TipoAvaliacao == TipoAvaliacao.TerceiraUnidade)
            .ToList();

        if (notasValidas.Count == 0)
            return 0;

        return notasValidas.Average(n => n.Valor);
    }

    public SituacaoAluno ObterSituacao()
    {
        var media = CalcularMedia();

        if (media >= 7)
            return SituacaoAluno.Aprovado;

        if (media >= 5)
            return SituacaoAluno.Recuperacao;

        return SituacaoAluno.Reprovado;
    }

    public void AdicionarOuAtualizarNota(Nota novaNota)
    {
        var notaExistente = Notas.FirstOrDefault(n =>
            n.DisciplinaId == novaNota.DisciplinaId &&
            n.TipoAvaliacao == novaNota.TipoAvaliacao);

        if (notaExistente is not null)
        {
            notaExistente.AlterarValor(novaNota.Valor);
            return;
        }

        Notas.Add(novaNota);
    }
}