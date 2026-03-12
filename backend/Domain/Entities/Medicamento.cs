namespace Domain.Entities;

public class Medicamento
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string PrincipioAtivo { get; set; } = string.Empty;
    public string FormaFarmaceutica { get; set; } = string.Empty;
    public ICollection<PrescricaoMedicamento> PrescricoesMedicamentos { get; set; } = new List<PrescricaoMedicamento>();
    public ICollection<MedicamentoFavorito> MedicamentosFavoritos { get; set; } = new List<MedicamentoFavorito>();
}
