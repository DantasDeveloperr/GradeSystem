using GradeSystem.Domain.Common;

namespace GradeSystem.Domain.Entities;

public class Disciplina : Entity
{
    public string Nome { get; private set; }

    public string Professor { get; private set; }

    public ICollection<Nota> Notas { get; private set; }

    public Disciplina(
        string nome,
        string professor)
    {
        Nome = nome;
        Professor = professor;

        Notas = new List<Nota>();
    }

    public void AtualizarDados(
        string nome,
        string professor)
    {
        Nome = nome;
        Professor = professor;
    }
}