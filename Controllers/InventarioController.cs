using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Zapateria.DTOs;
using Zapateria.Services;

namespace Zapateria.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventarioController : ControllerBase
{
    private readonly ICommonService<InventarioDto, InventarioInsertDto, InventarioUpdateDto> _service;
    private readonly IValidator<InventarioInsertDto> _insertValidator;
    private readonly IValidator<InventarioUpdateDto> _updateValidator;

    public InventarioController(
        [FromKeyedServices("inventarioService")] ICommonService<InventarioDto, InventarioInsertDto, InventarioUpdateDto> service,
        IValidator<InventarioInsertDto> insertValidator,
        IValidator<InventarioUpdateDto> updateValidator)
    {
        _service = service;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InventarioDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InventarioDto>> GetById(int id)
    {
        var inventario = await _service.GetById(id);
        return inventario is null ? NotFound() : Ok(inventario);
    }

    [HttpPost]
    public async Task<ActionResult<InventarioDto>> Add(InventarioInsertDto dto)
    {
        var validation = await _insertValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        var inventario = await _service.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = inventario.InventarioId }, inventario);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<InventarioDto>> Update(int id, InventarioUpdateDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        var inventario = await _service.Update(id, dto);
        return inventario is null ? NotFound() : Ok(inventario);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<InventarioDto>> Delete(int id)
    {
        try
        {
            var inventario = await _service.Delete(id);
            return inventario is null ? NotFound() : Ok(inventario);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}
