using GradeSystem.Application.DTOs;
using GradeSystem.Application.Repositories;
using GradeSystem.Application.Services.Interfaces;
using GradeSystem.Domain.Entities;

namespace GradeSystem.Application.Services;

public class DisciplinaService : IDisciplinaService
{
    private readonly IDisciplinaRepository _repository;

    public DisciplinaService(IDisciplinaRepository repository)
    {
        _repository = repository;
    }

    public async Task<DisciplinaResponse> CriarAsync(
        CriarDisciplinaRequest request)
    {
        var disciplina = new Disciplina(
            request.Nome.Trim(),
            request.Professor.Trim());

        await _repository.AdicionarAsync(disciplina);
        await _repository.SalvarAsync();

        return ConverterParaResponse(disciplina);
    }

    public async Task<List<DisciplinaResponse>> ListarAsync()
    {
        var disciplinas = await _repository.ListarAsync();

        return disciplinas
            .Select(ConverterParaResponse)
            .ToList();
    }

    public async Task<DisciplinaResponse?> ObterPorIdAsync(Guid id)
    {
        var disciplina = await _repository.ObterPorIdAsync(id);

        if (disciplina is null)
        {
            return null;
        }

        return ConverterParaResponse(disciplina);
    }

    public async Task<DisciplinaResponse?> AtualizarAsync(
        Guid id,
        AtualizarDisciplinaRequest request)
    {
        var disciplina = await _repository
            .ObterPorIdParaAtualizacaoAsync(id);

        if (disciplina is null)
        {
            return null;
        }

        disciplina.AtualizarDados(
            request.Nome.Trim(),
            request.Professor.Trim());

        await _repository.SalvarAsync();

        return ConverterParaResponse(disciplina);
    }

    public async Task<bool> ExcluirAsync(Guid id)
    {
        var disciplina = await _repository
            .ObterPorIdParaAtualizacaoAsync(id);

        if (disciplina is null)
        {
            return false;
        }

        await _repository.ExcluirAsync(disciplina);
        await _repository.SalvarAsync();

        return true;
    }

    private static DisciplinaResponse ConverterParaResponse(
        Disciplina disciplina)
    {
        return new DisciplinaResponse
        {
            Id = disciplina.Id,
            Nome = disciplina.Nome,
            Professor = disciplina.Professor
        };
    }
}