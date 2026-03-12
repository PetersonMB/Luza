using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (!context.Pacientes.Any())
        {
            context.Pacientes.AddRange(
                new Paciente { Id = Guid.NewGuid(), Nome = "João Silva", DataNascimento = new DateTime(1980, 5, 10), Sexo = "M", Endereco = "Rua A, 123", Telefone = "11999999999" },
                new Paciente { Id = Guid.NewGuid(), Nome = "Maria Souza", DataNascimento = new DateTime(1990, 8, 22), Sexo = "F", Endereco = "Rua B, 456", Telefone = "11888888888" }
            );
        }
        if (!context.Medicamentos.Any())
        {
            context.Medicamentos.AddRange(
                new Medicamento { Id = Guid.NewGuid(), Nome = "Dipirona", PrincipioAtivo = "Dipirona Monoidratada", FormaFarmaceutica = "Comprimido" },
                new Medicamento { Id = Guid.NewGuid(), Nome = "Amoxicilina", PrincipioAtivo = "Amoxicilina Tri-hidratada", FormaFarmaceutica = "Cápsula" }
            );
        }
        context.SaveChanges();
    }
}
