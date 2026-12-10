using Microsoft.AspNetCore.Mvc;
using Uniaraxa.API.Models;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/Instrumentos")]
public sealed class InstrumentoController(InstrumentoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Instrumento>>> GetAll()
    {
        return Ok(await service.ListAsync());
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(Instrumento), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Instrumento>> GetById(long id)
    {
        var instrumento = await service.FindAsync(id);
        return instrumento is null ? NotFound() : Ok(instrumento);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Instrumento), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Instrumento>> Create(int AnoFabricacao, decimal Valor, InstrumentoInput input)
    {
        var instrumento = await service.CreateAsync(input.Codigo, input.Categoria, input.Nome, AnoFabricacao, Valor);
        return CreatedAtAction(nameof(GetById), new { id = instrumento.Id }, instrumento);
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(long id, int AnoFabricacao, decimal Valor, InstrumentoInput input)
    {
        return await service.UpdateAsync(id, input.Codigo, input.Categoria, input.Nome, AnoFabricacao, Valor)
            ? NoContent()
            : NotFound();
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(long id)
    {
        return await service.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
