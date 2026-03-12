namespace Domain.Entities;

public enum TipoReceita
{
    Estruturada = 1,
    TextoLivre = 2
}

public class Prescricao
{
    public Guid Id { get; set; }
    public TipoReceita TipoReceita { get; set; }
    public DateTime Data { get; set; }
    public Guid PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;
    public Guid ProfissionalId { get; set; }
    public Profissional Profissional { get; set; } = null!;
    public ICollection<PrescricaoMedicamento> PrescricoesMedicamentos { get; set; } = new List<PrescricaoMedicamento>();
}
