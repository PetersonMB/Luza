
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfissionaisController : ControllerBase
{
    private readonly AppDbContext _context;
    public ProfissionaisController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Profissional>>> Get()
        => Ok(await _context.Profissionais.ToListAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Profissional>> GetById(Guid id)
    {
        var profissional = await _context.Profissionais.FindAsync(id);
        if (profissional == null) return NotFound();
        return Ok(profissional);
    }

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] Profissional profissional)
    {
        _context.Profissionais.Add(profissional);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = profissional.Id }, profissional);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Put(Guid id, [FromBody] Profissional profissional)
    {
        if (id != profissional.Id) return BadRequest();
        _context.Profissionais.Update(profissional);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var entity = await _context.Profissionais.FindAsync(id);
        if (entity == null) return NotFound();
        _context.Profissionais.Remove(entity);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
