using Domain.Entities;

namespace Domain.Interfaces;

public interface IPrescricaoRepository
{
    Task<IEnumerable<Prescricao>> ListarAsync();
    Task<Prescricao?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(Prescricao prescricao);
    Task AtualizarAsync(Prescricao prescricao);
    Task RemoverAsync(Guid id);
}
