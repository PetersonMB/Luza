
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
    private readonly AppDbContext _context;
    public PacientesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Paciente>>> Get()
        => Ok(await _context.Pacientes.ToListAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Paciente>> GetById(Guid id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente == null) return NotFound();
        return Ok(paciente);
    }

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] Paciente paciente)
    {
        _context.Pacientes.Add(paciente);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = paciente.Id }, paciente);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Put(Guid id, [FromBody] Paciente paciente)
    {
        if (id != paciente.Id) return BadRequest();
        _context.Pacientes.Update(paciente);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var entity = await _context.Pacientes.FindAsync(id);
        if (entity == null) return NotFound();
        _context.Pacientes.Remove(entity);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
