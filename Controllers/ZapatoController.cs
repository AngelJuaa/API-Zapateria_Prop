using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Zapateria.DTOs;
using Zapateria.Services;

namespace Zapateria.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ZapatoController : ControllerBase
{
    private readonly ICommonService<ZapatoDto, ZapatoInsertDto, ZapatoUpdateDto> _service;
    private readonly IValidator<ZapatoInsertDto> _insertValidator;
    private readonly IValidator<ZapatoUpdateDto> _updateValidator;
    private readonly ITipoCambioService _tipoCambioService;

    public ZapatoController(
        [FromKeyedServices("zapatoService")] ICommonService<ZapatoDto, ZapatoInsertDto, ZapatoUpdateDto> service,
        IValidator<ZapatoInsertDto> insertValidator,
        IValidator<ZapatoUpdateDto> updateValidator,
        ITipoCambioService tipoCambioService)
    {
        _service = service;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _tipoCambioService = tipoCambioService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ZapatoDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ZapatoDto>> GetById(int id)
    {
        var zapato = await _service.GetById(id);
        return zapato is null ? NotFound() : Ok(zapato);
    }

    [HttpPost]
    public async Task<ActionResult<ZapatoDto>> Add(ZapatoInsertDto dto)
    {
        var validation = await _insertValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        var zapato = await _service.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = zapato.ZapatoId }, zapato);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ZapatoDto>> Update(int id, ZapatoUpdateDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors);
        }

        var zapato = await _service.Update(id, dto);
        return zapato is null ? NotFound() : Ok(zapato);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ZapatoDto>> Delete(int id)
    {
        try
        {
            var zapato = await _service.Delete(id);
            return zapato is null ? NotFound() : Ok(zapato);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id:int}/precio-usd")]
    public async Task<ActionResult<PrecioUsdDto>> GetPrecioUsd(int id)
    {
        var zapato = await _service.GetById(id);
        if (zapato is null)
        {
            return NotFound();
        }

        try
        {
            return Ok(await _tipoCambioService.ConvertirAUsd(zapato));
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { mensaje = "El servicio de tipo de cambio no está disponible." });
        }
    }
}
