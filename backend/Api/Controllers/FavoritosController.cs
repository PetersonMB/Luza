
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Persistence;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoritosController : ControllerBase
{
    private readonly AppDbContext _context;
    public FavoritosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{profissionalId}")]
    public async Task<ActionResult<IEnumerable<Medicamento>>> GetFavoritos(Guid profissionalId)
    {
        var favoritos = _context.MedicamentosFavoritos
            .Where(f => f.ProfissionalId == profissionalId)
            .Select(f => f.Medicamento);
        return Ok(favoritos);
    }

    [HttpPost]
    public async Task<ActionResult> AddFavorito([FromBody] MedicamentoFavorito favorito)
    {
        _context.MedicamentosFavoritos.Add(favorito);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete]
    public async Task<ActionResult> RemoveFavorito([FromBody] MedicamentoFavorito favorito)
    {
        var entity = await _context.MedicamentosFavoritos.FindAsync(favorito.ProfissionalId, favorito.MedicamentoId);
        if (entity == null) return NotFound();
        _context.MedicamentosFavoritos.Remove(entity);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
