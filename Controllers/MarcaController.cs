using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Zapateria.DTOs;
using Zapateria.Services;

namespace Zapateria.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MarcaController : ControllerBase
{
    private readonly ICommonService<MarcaDto, MarcaInsertDto, MarcaUpdateDto> _service;
    private readonly IValidator<MarcaInsertDto> _insertValidator;
    private readonly IValidator<MarcaUpdateDto> _updateValidator;

    public MarcaController(
        [FromKeyedServices("marcaService")] ICommonService<MarcaDto, MarcaInsertDto, MarcaUpdateDto> service,
        IValidator<MarcaInsertDto> insertValidator,
        IValidator<MarcaUpdateDto> updateValidator)
    {
        _service = service;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MarcaDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MarcaDto>> GetById(int id)
    {
        var marca = await _service.GetById(id);
        return marca is null ? NotFound() : Ok(marca);
    }

    [HttpPost]
    public async Task<ActionResult<MarcaDto>> Add(MarcaInsertDto dto)
    {
        var validation = await _insertValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        try
        {
            var marca = await _service.Add(dto);
            return CreatedAtAction(nameof(GetById), new { id = marca.MarcaId }, marca);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MarcaDto>> Update(int id, MarcaUpdateDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        try
        {
            var marca = await _service.Update(id, dto);
            return marca is null ? NotFound() : Ok(marca);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<MarcaDto>> Delete(int id)
    {
        try
        {
            var marca = await _service.Delete(id);
            return marca is null ? NotFound() : Ok(marca);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}
