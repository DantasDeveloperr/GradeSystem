
using GradeSystem.Application.DTOs;
using GradeSystem.Application.Repositories;
using GradeSystem.Application.Services.Interfaces;
using GradeSystem.Domain.Entities;

namespace GradeSystem.Application.Services;

public class TurmaService : ITurmaService
{
    private readonly ITurmaRepository _repository;

    public TurmaService(ITurmaRepository repository)
    {
        _repository = repository;
    }

    public async Task<TurmaResponse> CriarAsync(
        CriarTurmaRequest request)
    {
        var turma = new Turma(
            request.Nome,
            request.Serie,
            request.AnoLetivo);

        await _repository.AdicionarAsync(turma);
        await _repository.SalvarAsync();

        return ConverterParaResponse(turma);
    }

    public async Task<List<TurmaResponse>> ListarAsync()
    {
        var turmas = await _repository.ListarAsync();

        return turmas
            .Select(ConverterParaResponse)
            .ToList();
    }

    public async Task<TurmaResponse?> ObterPorIdAsync(Guid id)
    {
        var turma = await _repository.ObterPorIdAsync(id);

        if (turma is null)
        {
            return null;
        }

        return ConverterParaResponse(turma);
    }

    public async Task<TurmaResponse?> AtualizarAsync(
        Guid id,
        AtualizarTurmaRequest request)
    {
        var turma = await _repository.ObterPorIdParaAtualizacaoAsync(id);

        if (turma is null)
        {
            return null;
        }

        turma.AtualizarDados(
            request.Nome,
            request.Serie,
            request.AnoLetivo);

        await _repository.SalvarAsync();

        return ConverterParaResponse(turma);
    }

    public async Task<bool> ExcluirAsync(Guid id)
    {
        var turma = await _repository.ObterPorIdParaAtualizacaoAsync(id);

        if (turma is null)
        {
            return false;
        }

        await _repository.ExcluirAsync(turma);
        await _repository.SalvarAsync();

        return true;
    }

    private static TurmaResponse ConverterParaResponse(Turma turma)
    {
        return new TurmaResponse
        {
            Id = turma.Id,
            Nome = turma.Nome,
            Serie = turma.Serie,
            AnoLetivo = turma.AnoLetivo
        };
    }
}
