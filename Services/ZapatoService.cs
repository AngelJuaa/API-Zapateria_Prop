using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Services;

public class ZapatoService : ICommonService<ZapatoDto, ZapatoInsertDto, ZapatoUpdateDto>
{
    private readonly IRepository<Zapato> _repository;
    private readonly IRepository<Inventario> _inventarioRepository;

    public ZapatoService(IRepository<Zapato> repository, IRepository<Inventario> inventarioRepository)
    {
        _repository = repository;
        _inventarioRepository = inventarioRepository;
    }

    public async Task<IEnumerable<ZapatoDto>> Get()
    {
        var entities = await _repository.Get();
        return entities.Select(ToDto);
    }

    public async Task<ZapatoDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<ZapatoDto> Add(ZapatoInsertDto dto)
    {
        var entity = new Zapato
        {
            Modelo = dto.Modelo.Trim(),
            Color = dto.Color.Trim(),
            Precio = dto.Precio,
            MarcaId = dto.MarcaId,
            CategoriaId = dto.CategoriaId,
        };

        await _repository.Add(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<ZapatoDto?> Update(int id, ZapatoUpdateDto dto)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        entity.Modelo = dto.Modelo.Trim();
        entity.Color = dto.Color.Trim();
        entity.Precio = dto.Precio;
        entity.MarcaId = dto.MarcaId;
        entity.CategoriaId = dto.CategoriaId;

        _repository.Update(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<ZapatoDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        if (await _inventarioRepository.Any(x => x.ZapatoId == id))
        {
            throw new InvalidOperationException("No se puede eliminar porque tiene registros de inventario relacionados.");
        }

        _repository.Delete(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    private static ZapatoDto ToDto(Zapato entity) => new()
    {
        ZapatoId = entity.ZapatoId,
        Modelo = entity.Modelo,
        Color = entity.Color,
        Precio = entity.Precio,
        MarcaId = entity.MarcaId,
        CategoriaId = entity.CategoriaId,
    };
}
