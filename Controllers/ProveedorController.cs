using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zapateria.DTOs;
using Zapateria.Services;

namespace Zapateria.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProveedorController : ControllerBase
{
    private readonly ICommonService<ProveedorDto, ProveedorInsertDto, ProveedorUpdateDto> _service;
    private readonly IValidator<ProveedorInsertDto> _insertValidator;
    private readonly IValidator<ProveedorUpdateDto> _updateValidator;

    public ProveedorController(
        [FromKeyedServices("proveedorService")] ICommonService<ProveedorDto, ProveedorInsertDto, ProveedorUpdateDto> service,
        IValidator<ProveedorInsertDto> insertValidator,
        IValidator<ProveedorUpdateDto> updateValidator)
    {
        _service = service;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProveedorDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProveedorDto>> GetById(int id)
    {
        var proveedor = await _service.GetById(id);
        return proveedor is null ? NotFound() : Ok(proveedor);
    }

    [HttpPost]
    public async Task<ActionResult<ProveedorDto>> Add(ProveedorInsertDto dto)
    {
        var validation = await _insertValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        var proveedor = await _service.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = proveedor.ProveedorId }, proveedor);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProveedorDto>> Update(int id, ProveedorUpdateDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        var proveedor = await _service.Update(id, dto);
        return proveedor is null ? NotFound() : Ok(proveedor);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ProveedorDto>> Delete(int id)
    {
        try
        {
            var proveedor = await _service.Delete(id);
            return proveedor is null ? NotFound() : Ok(proveedor);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}
