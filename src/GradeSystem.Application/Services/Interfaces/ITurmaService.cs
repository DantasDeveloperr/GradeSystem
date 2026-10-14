
using GradeSystem.Application.DTOs;

namespace GradeSystem.Application.Services.Interfaces;

public interface ITurmaService
{
    Task<TurmaResponse> CriarAsync(CriarTurmaRequest request);

    Task<List<TurmaResponse>> ListarAsync();

    Task<TurmaResponse?> ObterPorIdAsync(Guid id);

    Task<TurmaResponse?> AtualizarAsync(
        Guid id,
        AtualizarTurmaRequest request);

    Task<bool> ExcluirAsync(Guid id);
}
