using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zapateria.DTOs;
using Zapateria.Services;

namespace Zapateria.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class VentaController : ControllerBase
{
    private readonly ICommonService<VentaDto, VentaInsertDto, VentaUpdateDto> _service;
    private readonly IValidator<VentaInsertDto> _insertValidator;
    private readonly IValidator<VentaUpdateDto> _updateValidator;

    public VentaController(
        [FromKeyedServices("ventaService")] ICommonService<VentaDto, VentaInsertDto, VentaUpdateDto> service,
        IValidator<VentaInsertDto> insertValidator,
        IValidator<VentaUpdateDto> updateValidator)
    {
        _service = service;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VentaDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VentaDto>> GetById(int id)
    {
        var venta = await _service.GetById(id);
        return venta is null ? NotFound() : Ok(venta);
    }

    [HttpPost]
    public async Task<ActionResult<VentaDto>> Add(VentaInsertDto dto)
    {
        var validation = await _insertValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        var venta = await _service.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = venta.VentaId }, venta);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<VentaDto>> Update(int id, VentaUpdateDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        var venta = await _service.Update(id, dto);
        return venta is null ? NotFound() : Ok(venta);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<VentaDto>> Delete(int id)
    {
        var venta = await _service.Delete(id);
        return venta is null ? NotFound() : Ok(venta);
    }
}
