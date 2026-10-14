
namespace GradeSystem.Application.DTOs;

public class AtualizarTurmaRequest
{
    public required string Nome { get; set; }

    public required string Serie { get; set; }

    public int AnoLetivo { get; set; }
}
