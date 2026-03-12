namespace Domain.Entities;

public class PrescricaoMedicamento
{
    public Guid PrescricaoId { get; set; }
    public Prescricao Prescricao { get; set; } = null!;
    public Guid MedicamentoId { get; set; }
    public Medicamento Medicamento { get; set; } = null!;
    public string Dose { get; set; } = string.Empty;
    public string UnidadeMedida { get; set; } = string.Empty;
    public string Frequencia { get; set; } = string.Empty;
    public string ViaAdministracao { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public int DuracaoDias { get; set; }
    public bool UsoContinuo { get; set; }
    public string Observacao { get; set; } = string.Empty;
}
