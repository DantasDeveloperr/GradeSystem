using GradeSystem.Domain.Common;

namespace GradeSystem.Domain.Entities;

public class Aluno : Entity
{
    public string Matricula { get; private set; }

    public string Nome { get; private set; }

    public DateTime DataNascimento { get; private set; }

    public string Email { get; private set; }

    public string Telefone { get; private set; }

    // Chave estrangeira para Turma
    public Guid TurmaId { get; private set; }

    // Propriedade de navegação
    public Turma Turma { get; private set; }

    // Um aluno pode possuir várias notas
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
}