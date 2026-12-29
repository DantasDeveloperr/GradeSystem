using GradeSystem.Domain.Common;
using GradeSystem.Domain.Enums;
using GradeSystem.Domain.Exceptions;

namespace GradeSystem.Domain.Entities;

public class Aluno : Entity
{
    public string Matricula { get; private set; }

    public string Nome { get; private set; }

    public DateTime DataNascimento { get; private set; }

    public string Email { get; private set; }

    public string Telefone { get; private set; }

    public Guid TurmaId { get; private set; }

    public Turma Turma { get; private set; } = null!;

    public ICollection<Nota> Notas { get; private set; }

    public Aluno(
        string matricula,
        string nome,
        DateTime dataNascimento,
        string email,
        string telefone,
        Guid turmaId)
    {
        ValidarDados(
            matricula,
            nome,
            dataNascimento,
            email,
            telefone,
            turmaId);

        Matricula = matricula.Trim();
        Nome = nome.Trim();
        DataNascimento = dataNascimento;
        Email = email.Trim();
        Telefone = telefone.Trim();
        TurmaId = turmaId;

        Notas = new List<Nota>();
    }

    public void AtualizarDados(
        string matricula,
        string nome,
        DateTime dataNascimento,
        string email,
        string telefone,
        Guid turmaId)
    {
        ValidarDados(
            matricula,
            nome,
            dataNascimento,
            email,
            telefone,
            turmaId);

        Matricula = matricula.Trim();
        Nome = nome.Trim();
        DataNascimento = dataNascimento;
        Email = email.Trim();
        Telefone = telefone.Trim();
        TurmaId = turmaId;

        SetUpdatedAt();
    }

    private static void ValidarDados(
        string matricula,
        string nome,
        DateTime dataNascimento,
        string email,
        string telefone,
        Guid turmaId)
    {
        if (string.IsNullOrWhiteSpace(matricula))
            throw new DomainException("A matrícula do aluno é obrigatória.");

        if (matricula.Trim().Length > 20)
            throw new DomainException("A matrícula deve ter no máximo 20 caracteres.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome do aluno é obrigatório.");

        if (nome.Trim().Length > 150)
            throw new DomainException("O nome deve ter no máximo 150 caracteres.");

        if (dataNascimento == default || dataNascimento.Date > DateTime.UtcNow.Date)
            throw new DomainException("A data de nascimento deve ser válida e não pode estar no futuro.");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("O e-mail do aluno é obrigatório.");

        if (email.Trim().Length > 150)
            throw new DomainException("O e-mail deve ter no máximo 150 caracteres.");

        if (!System.Net.Mail.MailAddress.TryCreate(email.Trim(), out var endereco)
            || !string.Equals(endereco.Address, email.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new DomainException("O e-mail informado é inválido.");

        if (string.IsNullOrWhiteSpace(telefone))
            throw new DomainException("O telefone do aluno é obrigatório.");

        if (telefone.Trim().Length > 20)
            throw new DomainException("O telefone deve ter no máximo 20 caracteres.");

        if (turmaId == Guid.Empty)
            throw new DomainException("A turma do aluno deve ser informada.");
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