using GradeSystem.Application.DTOs;

namespace GradeSystem.Application.Services.Interfaces;

public interface IAlunoService
{
    Task<AlunoResponse> CriarAsync(CriarAlunoRequest request);

    Task<List<AlunoResponse>> ListarAsync();

    Task<AlunoResponse?> ObterPorIdAsync(Guid id);

    Task<AlunoResponse?> AtualizarAsync(
        Guid id,
        AtualizarAlunoRequest request);

    Task<bool> ExcluirAsync(Guid id);
}