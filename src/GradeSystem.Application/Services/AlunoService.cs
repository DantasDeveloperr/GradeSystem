
using GradeSystem.Domain.Exceptions;
using GradeSystem.Application.DTOs;
using GradeSystem.Application.Repositories;
using GradeSystem.Application.Services.Interfaces;
using GradeSystem.Domain.Entities;

namespace GradeSystem.Application.Services;

public class AlunoService : IAlunoService
{
    private readonly IAlunoRepository _repository;
    private readonly ITurmaRepository _turmaRepository;

    public AlunoService(
        IAlunoRepository repository,
        ITurmaRepository turmaRepository)
    {
        _repository = repository;
        _turmaRepository = turmaRepository;
    }

    public async Task<AlunoResponse> CriarAsync(
        CriarAlunoRequest request)
    {
        if (await _repository.ExisteMatriculaAsync(
            request.Matricula.Trim()))
        {
            throw new DomainException(
                "Já existe um aluno cadastrado com esta matrícula.");
        }

        var turma = await _turmaRepository.ObterPorIdAsync(
            request.TurmaId);

        if (turma is null)
        {
            throw new DomainException(
                "A turma informada não existe.");
        }

        var aluno = new Aluno(
            request.Matricula,
            request.Nome,
            request.DataNascimento,
            request.Email,
            request.Telefone,
            request.TurmaId);

        await _repository.AdicionarAsync(aluno);
        await _repository.SalvarAsync();

        return ConverterParaResponse(aluno);
    }

    public async Task<List<AlunoResponse>> ListarAsync()
    {
        var alunos = await _repository.ListarAsync();

        return alunos
            .Select(ConverterParaResponse)
            .ToList();
    }

    public async Task<AlunoResponse?> ObterPorIdAsync(Guid id)
    {
        var aluno = await _repository.ObterPorIdAsync(id);

        if (aluno is null)
        {
            return null;
        }

        return ConverterParaResponse(aluno);
    }

    public async Task<AlunoResponse?> AtualizarAsync(
        Guid id,
        AtualizarAlunoRequest request)
    {
        var aluno = await _repository
            .ObterPorIdParaAtualizacaoAsync(id);

        if (aluno is null)
        {
            return null;
        }

        if (await _repository.ExisteMatriculaAsync(
            request.Matricula.Trim(),
            ignorarAlunoId: id))
        {
            throw new DomainException(
                "Já existe outro aluno cadastrado com esta matrícula.");
        }

        var turma = await _turmaRepository.ObterPorIdAsync(
            request.TurmaId);

        if (turma is null)
        {
            throw new DomainException(
                "A turma informada não existe.");
        }

        aluno.AtualizarDados(
            request.Matricula,
            request.Nome,
            request.DataNascimento,
            request.Email,
            request.Telefone,
            request.TurmaId);

        await _repository.SalvarAsync();

        return ConverterParaResponse(aluno);
    }

    public async Task<bool> ExcluirAsync(Guid id)
    {
        var aluno = await _repository
            .ObterPorIdParaAtualizacaoAsync(id);

        if (aluno is null)
        {
            return false;
        }

        await _repository.ExcluirAsync(aluno);
        await _repository.SalvarAsync();

        return true;
    }

    private static AlunoResponse ConverterParaResponse(Aluno aluno)
    {
        return new AlunoResponse
        {
            Id = aluno.Id,
            Matricula = aluno.Matricula,
            Nome = aluno.Nome,
            DataNascimento = aluno.DataNascimento,
            Email = aluno.Email,
            Telefone = aluno.Telefone,
            TurmaId = aluno.TurmaId
        };
    }
}
