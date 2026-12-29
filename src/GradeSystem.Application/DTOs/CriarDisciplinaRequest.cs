using System.ComponentModel.DataAnnotations;

namespace GradeSystem.Application.DTOs;

public class CriarDisciplinaRequest
{
    [Required]
    [StringLength(100)]
    public required string Nome { get; set; }

    [Required]
    [StringLength(150)]
    public required string Professor { get; set; }
}