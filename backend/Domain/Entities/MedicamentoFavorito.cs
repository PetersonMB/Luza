namespace Domain.Entities;

public class MedicamentoFavorito
{
    public Guid ProfissionalId { get; set; }
    public Profissional Profissional { get; set; } = null!;
    public Guid MedicamentoId { get; set; }
    public Medicamento Medicamento { get; set; } = null!;
}
