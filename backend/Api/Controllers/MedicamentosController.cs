
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicamentosController : ControllerBase
{
    private readonly AppDbContext _context;
    public MedicamentosController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Medicamento>>> Get([FromQuery] string? principioAtivo = null, [FromQuery] string? nome = null)
    {
        var query = _context.Medicamentos.AsQueryable();
        if (!string.IsNullOrEmpty(principioAtivo))
            query = query.Where(m => m.PrincipioAtivo.Contains(principioAtivo));
        if (!string.IsNullOrEmpty(nome))
            query = query.Where(m => m.Nome.Contains(nome));
        return Ok(await query.ToListAsync());
    }

    // Permitir prescrição de itens não cadastrados: basta aceitar medicamentos sem Id (não cadastrados) na prescrição

    [HttpGet("{id}")]
    public async Task<ActionResult<Medicamento>> GetById(Guid id)
    {
        var medicamento = await _context.Medicamentos.FindAsync(id);
        if (medicamento == null) return NotFound();
        return Ok(medicamento);
    }

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] Medicamento medicamento)
    {
        _context.Medicamentos.Add(medicamento);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = medicamento.Id }, medicamento);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Put(Guid id, [FromBody] Medicamento medicamento)
    {
        if (id != medicamento.Id) return BadRequest();
        _context.Medicamentos.Update(medicamento);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var entity = await _context.Medicamentos.FindAsync(id);
        if (entity == null) return NotFound();
        _context.Medicamentos.Remove(entity);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
