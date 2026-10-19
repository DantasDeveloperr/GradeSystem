
using GradeSystem.Application.DTOs;
using GradeSystem.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GradeSystem.API.Controllers;

/// <summary>
/// Gerencia as operações de consulta, criação, atualização e exclusão de alunos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AlunoController : ControllerBase
{
    private readonly IAlunoService _alunoService;

    public AlunoController(IAlunoService alunoService)
    {
        _alunoService = alunoService;
    }

    /// <summary>
    /// Cria um novo aluno.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AlunoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AlunoResponse>> Criar(
        [FromBody] CriarAlunoRequest request)
    {
        var aluno = await _alunoService.CriarAsync(request);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { id = aluno.Id },
            aluno);
    }

    /// <summary>
    /// Lista todos os alunos cadastrados.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<AlunoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AlunoResponse>>> Listar()
    {
        var alunos = await _alunoService.ListarAsync();

        return Ok(alunos);
    }

    /// <summary>
    /// Consulta um aluno pelo identificador.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AlunoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlunoResponse>> ObterPorId(Guid id)
    {
        var aluno = await _alunoService.ObterPorIdAsync(id);

        if (aluno is null)
        {
            return NotFound();
        }

        return Ok(aluno);
    }

    /// <summary>
    /// Atualiza os dados de um aluno existente.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AlunoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlunoResponse>> Atualizar(
        Guid id,
        [FromBody] AtualizarAlunoRequest request)
    {
        var aluno = await _alunoService.AtualizarAsync(id, request);

        if (aluno is null)
        {
            return NotFound();
        }

        return Ok(aluno);
    }

    /// <summary>
    /// Exclui um aluno pelo identificador.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var excluido = await _alunoService.ExcluirAsync(id);

        if (!excluido)
        {
            return NotFound();
        }

        return NoContent();
    }
}
