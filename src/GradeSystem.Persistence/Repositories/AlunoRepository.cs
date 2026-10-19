using GradeSystem.Application.Repositories;
using GradeSystem.Domain.Entities;
using GradeSystem.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace GradeSystem.Persistence.Repositories;

public class AlunoRepository : IAlunoRepository
{
    private readonly GradeSystemDbContext _context;

    public AlunoRepository(GradeSystemDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Aluno aluno)
    {
        await _context.Alunos.AddAsync(aluno);
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<List<Aluno>> ListarAsync()
    {
        return await _context.Alunos
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Aluno?> ObterPorIdAsync(Guid id)
    {
        return await _context.Alunos
            .AsNoTracking()
            .FirstOrDefaultAsync(aluno => aluno.Id == id);
    }

    public async Task<Aluno?> ObterPorIdParaAtualizacaoAsync(Guid id)
    {
        return await _context.Alunos
            .FirstOrDefaultAsync(aluno => aluno.Id == id);
    }

    public Task ExcluirAsync(Aluno aluno)
    {
        _context.Alunos.Remove(aluno);

        return Task.CompletedTask;
    }

    public async Task<bool> ExisteMatriculaAsync(
    string matricula,
    Guid? ignorarAlunoId = null)
{
    var consulta = _context.Alunos
        .AsNoTracking()
        .Where(aluno => aluno.Matricula == matricula);

    if (ignorarAlunoId.HasValue)
    {
        consulta = consulta.Where(
            aluno => aluno.Id != ignorarAlunoId.Value);
    }

    return await consulta.AnyAsync();
}

}