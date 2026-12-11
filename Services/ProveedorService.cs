using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Services;

public class ProveedorService : ICommonService<ProveedorDto, ProveedorInsertDto, ProveedorUpdateDto>
{
    private readonly IRepository<Proveedor> _repository;
    private readonly IRepository<Marca> _marcaRepository;

    public ProveedorService(IRepository<Proveedor> repository, IRepository<Marca> marcaRepository)
    {
        _repository = repository;
        _marcaRepository = marcaRepository;
    }

    public async Task<IEnumerable<ProveedorDto>> Get()
    {
        var entities = await _repository.Get();
        return entities.Select(ToDto);
    }

    public async Task<ProveedorDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<ProveedorDto> Add(ProveedorInsertDto dto)
    {
        var entity = new Proveedor
        {
            Nombre = dto.Nombre.Trim(),
            Pais = dto.Pais.Trim(),
            Telefono = dto.Telefono.Trim(),
        };

        await _repository.Add(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<ProveedorDto?> Update(int id, ProveedorUpdateDto dto)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        entity.Nombre = dto.Nombre.Trim();
        entity.Pais = dto.Pais.Trim();
        entity.Telefono = dto.Telefono.Trim();

        _repository.Update(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<ProveedorDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        if (await _marcaRepository.Any(x => x.ProveedorId == id))
        {
            throw new InvalidOperationException("No se puede eliminar porque tiene marcas relacionados.");
        }

        _repository.Delete(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    private static ProveedorDto ToDto(Proveedor entity) => new()
    {
        ProveedorId = entity.ProveedorId,
        Nombre = entity.Nombre,
        Pais = entity.Pais,
        Telefono = entity.Telefono,
    };
}
