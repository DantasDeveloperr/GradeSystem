using System.ComponentModel.DataAnnotations;

namespace GradeSystem.Application.DTOs;

public class AtualizarTurmaRequest
{
    [Required]
    [StringLength(100)]
    public required string Nome { get; set; }

    [Required]
    [StringLength(50)]
    public required string Serie { get; set; }

    [Range(2000, 2100)]
    public int AnoLetivo { get; set; }
}