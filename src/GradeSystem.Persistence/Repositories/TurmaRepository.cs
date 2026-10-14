
using GradeSystem.Application.Repositories;
using GradeSystem.Domain.Entities;
using GradeSystem.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace GradeSystem.Persistence.Repositories;

public class TurmaRepository : ITurmaRepository
{
    private readonly GradeSystemDbContext _context;

    public TurmaRepository(GradeSystemDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Turma turma)
    {
        await _context.Turmas.AddAsync(turma);
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<List<Turma>> ListarAsync()
    {
        return await _context.Turmas
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Turma?> ObterPorIdAsync(Guid id)
    {
        return await _context.Turmas
            .AsNoTracking()
            .FirstOrDefaultAsync(turma => turma.Id == id);
    }

    public async Task<Turma?> ObterPorIdParaAtualizacaoAsync(Guid id)
    {
        return await _context.Turmas
            .FirstOrDefaultAsync(turma => turma.Id == id);
    }

    public Task ExcluirAsync(Turma turma)
    {
        _context.Turmas.Remove(turma);

        return Task.CompletedTask;
    }
}
