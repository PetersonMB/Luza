namespace Domain.Entities;

public class Profissional
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CRM { get; set; } = string.Empty;
    public string UF { get; set; } = string.Empty;
    public string CNES { get; set; } = string.Empty;
    public ICollection<Prescricao> Prescricoes { get; set; } = new List<Prescricao>();
    public ICollection<MedicamentoFavorito> MedicamentosFavoritos { get; set; } = new List<MedicamentoFavorito>();
}
