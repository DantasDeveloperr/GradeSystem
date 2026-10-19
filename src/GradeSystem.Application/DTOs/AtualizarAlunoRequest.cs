using System.ComponentModel.DataAnnotations;

namespace GradeSystem.Application.DTOs;

public class AtualizarAlunoRequest
{
    [Required]
    [StringLength(20)]
    public required string Matricula { get; set; }

    [Required]
    [StringLength(150)]
    public required string Nome { get; set; }

    [Required]
    public DateTime DataNascimento { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public required string Email { get; set; }

    [Required]
    [StringLength(20)]
    public required string Telefone { get; set; }

    [Required]
    public Guid TurmaId { get; set; }
}