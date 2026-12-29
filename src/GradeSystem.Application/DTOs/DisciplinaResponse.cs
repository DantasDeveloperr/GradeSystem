namespace GradeSystem.Application.DTOs;

public class DisciplinaResponse
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Professor { get; set; } = string.Empty;
}