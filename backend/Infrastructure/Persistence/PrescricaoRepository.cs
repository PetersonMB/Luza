using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class PrescricaoRepository : IPrescricaoRepository
{
    private readonly AppDbContext _context;
    public PrescricaoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Prescricao>> ListarAsync() => await _context.Prescricoes.Include(p => p.Medicamentos).ToListAsync();
    public async Task<Prescricao?> ObterPorIdAsync(Guid id) => await _context.Prescricoes.Include(p => p.Medicamentos).FirstOrDefaultAsync(p => p.Id == id);
    public async Task AdicionarAsync(Prescricao prescricao)
    {
        _context.Prescricoes.Add(prescricao);
        await _context.SaveChangesAsync();
    }
    public async Task AtualizarAsync(Prescricao prescricao)
    {
        _context.Prescricoes.Update(prescricao);
        await _context.SaveChangesAsync();
    }
    public async Task RemoverAsync(Guid id)
    {
        var entity = await _context.Prescricoes.FindAsync(id);
        if (entity != null)
        {
            _context.Prescricoes.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
