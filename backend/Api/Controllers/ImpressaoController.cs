
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImpressaoController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;
    public ImpressaoController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    [HttpGet("{prescricaoId}")]
    public async Task<ActionResult<object>> Imprimir(Guid prescricaoId)
    {
        var prescricao = await _context.Prescricoes
            .Include(p => p.Paciente)
            .Include(p => p.Profissional)
            .Include(p => p.PrescricoesMedicamentos)
                .ThenInclude(pm => pm.Medicamento)
            .FirstOrDefaultAsync(p => p.Id == prescricaoId);
        if (prescricao == null) return NotFound();

        // Dados da instituição
        var instituicao = new
        {
            Nome = _config["Instituicao:Nome"],
            CNES = _config["Instituicao:CNES"],
            Endereco = _config["Instituicao:Endereco"],
            Telefone = _config["Instituicao:Telefone"]
        };

        // Lógica condicional para antimicrobianos
        bool contemAntimicrobiano = prescricao.PrescricoesMedicamentos.Any(pm =>
            pm.Medicamento.PrincipioAtivo != null && pm.Medicamento.PrincipioAtivo.ToLower().Contains("antimicrobiano"));

        var resultado = new
        {
            Paciente = prescricao.Paciente,
            Profissional = prescricao.Profissional,
            prescricao.Data,
            prescricao.TipoReceita,
            Itens = prescricao.PrescricoesMedicamentos.Select(pm => new {
                Medicamento = pm.Medicamento.Nome,
                pm.Dose,
                pm.UnidadeMedida,
                pm.Frequencia,
                pm.ViaAdministracao,
                pm.DataInicio,
                pm.DuracaoDias,
                pm.UsoContinuo,
                pm.Observacao
            }),
            Instituicao = instituicao,
            MostrarIdadeSexo = contemAntimicrobiano ? new { prescricao.Paciente.DataNascimento, prescricao.Paciente.Sexo } : null
        };
        return Ok(resultado);
    }
}
