using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Zapateria.DTOs;
using Zapateria.Services;

namespace Zapateria.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriaController : ControllerBase
{
    private readonly ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto> _service;
    private readonly IValidator<CategoriaInsertDto> _insertValidator;
    private readonly IValidator<CategoriaUpdateDto> _updateValidator;

    public CategoriaController(
        [FromKeyedServices("categoriaService")] ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto> service,
        IValidator<CategoriaInsertDto> insertValidator,
        IValidator<CategoriaUpdateDto> updateValidator)
    {
        _service = service;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> GetById(int id)
    {
        var categoria = await _service.GetById(id);
        return categoria is null ? NotFound() : Ok(categoria);
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Add(CategoriaInsertDto dto)
    {
        var validation = await _insertValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        try
        {
            var categoria = await _service.Add(dto);
            return CreatedAtAction(nameof(GetById), new { id = categoria.CategoriaId }, categoria);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> Update(int id, CategoriaUpdateDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        try
        {
            var categoria = await _service.Update(id, dto);
            return categoria is null ? NotFound() : Ok(categoria);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> Delete(int id)
    {
        try
        {
            var categoria = await _service.Delete(id);
            return categoria is null ? NotFound() : Ok(categoria);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}
