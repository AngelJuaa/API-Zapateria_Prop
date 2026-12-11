using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Services;

public class InventarioService : ICommonService<InventarioDto, InventarioInsertDto, InventarioUpdateDto>
{
    private readonly IRepository<Inventario> _repository;
    private readonly IRepository<Venta> _ventaRepository;

    public InventarioService(IRepository<Inventario> repository, IRepository<Venta> ventaRepository)
    {
        _repository = repository;
        _ventaRepository = ventaRepository;
    }

    public async Task<IEnumerable<InventarioDto>> Get()
    {
        var entities = await _repository.Get();
        return entities.Select(ToDto);
    }

    public async Task<InventarioDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<InventarioDto> Add(InventarioInsertDto dto)
    {
        var entity = new Inventario
        {
            ZapatoId = dto.ZapatoId,
            Talla = dto.Talla,
            Cantidad = dto.Cantidad,
            Ubicacion = dto.Ubicacion.Trim(),
            FechaIngreso = dto.FechaIngreso,
        };

        await _repository.Add(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<InventarioDto?> Update(int id, InventarioUpdateDto dto)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        entity.ZapatoId = dto.ZapatoId;
        entity.Talla = dto.Talla;
        entity.Cantidad = dto.Cantidad;
        entity.Ubicacion = dto.Ubicacion.Trim();
        entity.FechaIngreso = dto.FechaIngreso;

        _repository.Update(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<InventarioDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        if (await _ventaRepository.Any(x => x.InventarioId == id))
        {
            throw new InvalidOperationException("No se puede eliminar porque tiene ventas relacionados.");
        }

        _repository.Delete(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    private static InventarioDto ToDto(Inventario entity) => new()
    {
        InventarioId = entity.InventarioId,
        ZapatoId = entity.ZapatoId,
        Talla = entity.Talla,
        Cantidad = entity.Cantidad,
        Ubicacion = entity.Ubicacion,
        FechaIngreso = entity.FechaIngreso,
    };
}
