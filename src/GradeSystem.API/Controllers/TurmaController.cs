
using GradeSystem.Application.DTOs;
using GradeSystem.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GradeSystem.API.Controllers;

/// <summary>
/// Gerencia as operações de consulta, criação, atualização e exclusão de turmas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TurmaController : ControllerBase
{
    private readonly ITurmaService _turmaService;

    public TurmaController(ITurmaService turmaService)
    {
        _turmaService = turmaService;
    }

    /// <summary>
    /// Cria uma nova turma.
    /// </summary>
    /// <param name="request">Dados necessários para cadastrar a turma.</param>
    /// <returns>A turma criada, incluindo seu identificador.</returns>
    /// <response code="201">Turma criada com sucesso.</response>
    /// <response code="400">Os dados enviados são inválidos.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TurmaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TurmaResponse>> Criar(
        [FromBody] CriarTurmaRequest request)
    {
        var turma = await _turmaService.CriarAsync(request);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { id = turma.Id },
            turma);
    }

    /// <summary>
    /// Lista todas as turmas cadastradas.
    /// </summary>
    /// <returns>Lista de turmas.</returns>
    /// <response code="200">Lista retornada com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<TurmaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TurmaResponse>>> Listar()
    {
        var turmas = await _turmaService.ListarAsync();
        return Ok(turmas);
    }

    /// <summary>
    /// Consulta uma turma pelo identificador.
    /// </summary>
    /// <param name="id">Identificador único da turma.</param>
    /// <returns>Dados da turma encontrada.</returns>
    /// <response code="200">Turma encontrada.</response>
    /// <response code="404">Nenhuma turma foi encontrada com esse identificador.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TurmaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TurmaResponse>> ObterPorId(Guid id)
    {
        var turma = await _turmaService.ObterPorIdAsync(id);

        if (turma is null)
        {
            return NotFound();
        }

        return Ok(turma);
    }

    /// <summary>
    /// Atualiza os dados de uma turma existente.
    /// </summary>
    /// <param name="id">Identificador único da turma.</param>
    /// <param name="request">Novos dados da turma.</param>
    /// <returns>Dados atualizados da turma.</returns>
    /// <response code="200">Turma atualizada com sucesso.</response>
    /// <response code="400">Os dados enviados são inválidos.</response>
    /// <response code="404">Nenhuma turma foi encontrada com esse identificador.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TurmaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TurmaResponse>> Atualizar(
        Guid id,
        [FromBody] AtualizarTurmaRequest request)
    {
        var turma = await _turmaService.AtualizarAsync(id, request);

        if (turma is null)
        {
            return NotFound();
        }

        return Ok(turma);
    }

    /// <summary>
    /// Exclui uma turma pelo identificador.
    /// </summary>
    /// <param name="id">Identificador único da turma.</param>
    /// <response code="204">Turma excluída com sucesso.</response>
    /// <response code="404">Nenhuma turma foi encontrada com esse identificador.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var excluida = await _turmaService.ExcluirAsync(id);

        if (!excluida)
        {
            return NotFound();
        }

        return NoContent();
    }
}
