using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Services;

public class VentaService : ICommonService<VentaDto, VentaInsertDto, VentaUpdateDto>
{
    private readonly IRepository<Venta> _repository;

    public VentaService(IRepository<Venta> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<VentaDto>> Get()
    {
        var entities = await _repository.Get();
        return entities.Select(ToDto);
    }

    public async Task<VentaDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<VentaDto> Add(VentaInsertDto dto)
    {
        var entity = new Venta
        {
            InventarioId = dto.InventarioId,
            Cantidad = dto.Cantidad,
            PrecioUnitario = dto.PrecioUnitario,
            FechaVenta = dto.FechaVenta,
            NombreCliente = dto.NombreCliente.Trim(),
        };

        await _repository.Add(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<VentaDto?> Update(int id, VentaUpdateDto dto)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        entity.InventarioId = dto.InventarioId;
        entity.Cantidad = dto.Cantidad;
        entity.PrecioUnitario = dto.PrecioUnitario;
        entity.FechaVenta = dto.FechaVenta;
        entity.NombreCliente = dto.NombreCliente.Trim();

        _repository.Update(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<VentaDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        _repository.Delete(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    private static VentaDto ToDto(Venta entity) => new()
    {
        VentaId = entity.VentaId,
        InventarioId = entity.InventarioId,
        Cantidad = entity.Cantidad,
        PrecioUnitario = entity.PrecioUnitario,
        FechaVenta = entity.FechaVenta,
        NombreCliente = entity.NombreCliente,
    };
}
