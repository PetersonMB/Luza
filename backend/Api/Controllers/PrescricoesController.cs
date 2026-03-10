using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrescricoesController : ControllerBase
{
    private readonly PrescricaoService _service;
    public PrescricoesController(PrescricaoService service)
    {
        _service = service;
    }

    [HttpGet]
    [EnableQuery]
    public async Task<ActionResult<IEnumerable<Prescricao>>> Get()
        => Ok(await _service.ListarAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Prescricao>> GetById(Guid id)
    {
        var prescricao = await _service.ObterPorIdAsync(id);
        if (prescricao == null) return NotFound();
        return Ok(prescricao);
    }

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] Prescricao prescricao)
    {
        await _service.AdicionarAsync(prescricao);
        return CreatedAtAction(nameof(GetById), new { id = prescricao.Id }, prescricao);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Put(Guid id, [FromBody] Prescricao prescricao)
    {
        if (id != prescricao.Id) return BadRequest();
        await _service.AtualizarAsync(prescricao);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _service.RemoverAsync(id);
        return NoContent();
    }
}
