namespace GradeSystem.Application.DTOs;

public class AlunoResponse
{
    public Guid Id { get; set; }

    public string Matricula { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;

    public DateTime DataNascimento { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    public Guid TurmaId { get; set; }
}