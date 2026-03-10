namespace Domain.Entities;

public class Prescricao
{
    public Guid Id { get; set; }
    public string Paciente { get; set; } = string.Empty;
    public string Medico { get; set; } = string.Empty;
    public DateTime Data { get; set; }
    public List<Medicamento> Medicamentos { get; set; } = new();
}

public class Medicamento
{
    public string Nome { get; set; } = string.Empty;
    public string Dosagem { get; set; } = string.Empty;
    public string Frequencia { get; set; } = string.Empty;
}
