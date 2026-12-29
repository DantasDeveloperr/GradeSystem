using GradeSystem.Application.DTOs;
using GradeSystem.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GradeSystem.API.Controllers;

/// <summary>
/// Gerencia as operações de consulta, criação, atualização e exclusão de disciplinas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DisciplinaController : ControllerBase
{
    private readonly IDisciplinaService _disciplinaService;

    public DisciplinaController(IDisciplinaService disciplinaService)
    {
        _disciplinaService = disciplinaService;
    }

    /// <summary>
    /// Cria uma nova disciplina.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(DisciplinaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DisciplinaResponse>> Criar(
        [FromBody] CriarDisciplinaRequest request)
    {
        var disciplina = await _disciplinaService.CriarAsync(request);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { id = disciplina.Id },
            disciplina);
    }

    /// <summary>
    /// Lista todas as disciplinas cadastradas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<DisciplinaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DisciplinaResponse>>> Listar()
    {
        var disciplinas = await _disciplinaService.ListarAsync();

        return Ok(disciplinas);
    }

    /// <summary>
    /// Consulta uma disciplina pelo identificador.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DisciplinaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DisciplinaResponse>> ObterPorId(Guid id)
    {
        var disciplina = await _disciplinaService.ObterPorIdAsync(id);

        if (disciplina is null)
        {
            return NotFound();
        }

        return Ok(disciplina);
    }

    /// <summary>
    /// Atualiza os dados de uma disciplina existente.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(DisciplinaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DisciplinaResponse>> Atualizar(
        Guid id,
        [FromBody] AtualizarDisciplinaRequest request)
    {
        var disciplina = await _disciplinaService.AtualizarAsync(id, request);

        if (disciplina is null)
        {
            return NotFound();
        }

        return Ok(disciplina);
    }

    /// <summary>
    /// Exclui uma disciplina pelo identificador.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var excluida = await _disciplinaService.ExcluirAsync(id);

        if (!excluida)
        {
            return NotFound();
        }

        return NoContent();
    }
}