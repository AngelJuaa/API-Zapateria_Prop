using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Services;

public class MarcaService : ICommonService<MarcaDto, MarcaInsertDto, MarcaUpdateDto>
{
    private readonly IRepository<Marca> _repository;
    private readonly IRepository<Zapato> _zapatoRepository;

    public MarcaService(IRepository<Marca> repository, IRepository<Zapato> zapatoRepository)
    {
        _repository = repository;
        _zapatoRepository = zapatoRepository;
    }

    public async Task<IEnumerable<MarcaDto>> Get()
    {
        var entities = await _repository.Get();
        return entities.Select(ToDto);
    }

    public async Task<MarcaDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<MarcaDto> Add(MarcaInsertDto dto)
    {
        var nombre = dto.Nombre.Trim();
        await EnsureUniqueNombre(nombre, 0);

        var entity = new Marca
        {
            Nombre = dto.Nombre.Trim(),
            ProveedorId = dto.ProveedorId,
        };

        await _repository.Add(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<MarcaDto?> Update(int id, MarcaUpdateDto dto)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        await EnsureUniqueNombre(dto.Nombre.Trim(), id);

        entity.Nombre = dto.Nombre.Trim();
        entity.ProveedorId = dto.ProveedorId;

        _repository.Update(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<MarcaDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        if (await _zapatoRepository.Any(x => x.MarcaId == id))
        {
            throw new InvalidOperationException("No se puede eliminar porque tiene zapatos relacionados.");
        }

        _repository.Delete(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    private async Task EnsureUniqueNombre(string nombre, int currentId)
    {
        if (await _repository.Any(x => x.Nombre == nombre && x.MarcaId != currentId))
        {
            throw new InvalidOperationException("Ya existe un registro con ese nombre.");
        }
    }

    private static MarcaDto ToDto(Marca entity) => new()
    {
        MarcaId = entity.MarcaId,
        Nombre = entity.Nombre,
        ProveedorId = entity.ProveedorId,
    };
}
