using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class PrescricaoService
{
    private readonly IPrescricaoRepository _repo;
    public PrescricaoService(IPrescricaoRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Prescricao>> ListarAsync() => _repo.ListarAsync();
    public Task<Prescricao?> ObterPorIdAsync(Guid id) => _repo.ObterPorIdAsync(id);
    public Task AdicionarAsync(Prescricao prescricao) => _repo.AdicionarAsync(prescricao);
    public Task AtualizarAsync(Prescricao prescricao) => _repo.AtualizarAsync(prescricao);
    public Task RemoverAsync(Guid id) => _repo.RemoverAsync(id);
}
