using GradeSystem.Application.DTOs;

namespace GradeSystem.Application.Services.Interfaces;

public interface IDisciplinaService
{
    Task<DisciplinaResponse> CriarAsync(CriarDisciplinaRequest request);

    Task<List<DisciplinaResponse>> ListarAsync();

    Task<DisciplinaResponse?> ObterPorIdAsync(Guid id);

    Task<DisciplinaResponse?> AtualizarAsync(
        Guid id,
        AtualizarDisciplinaRequest request);

    Task<bool> ExcluirAsync(Guid id);
}