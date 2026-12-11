using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Services;

public class CategoriaService : ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto>
{
    private readonly IRepository<Categoria> _repository;
    private readonly IRepository<Zapato> _zapatoRepository;

    public CategoriaService(IRepository<Categoria> repository, IRepository<Zapato> zapatoRepository)
    {
        _repository = repository;
        _zapatoRepository = zapatoRepository;
    }

    public async Task<IEnumerable<CategoriaDto>> Get()
    {
        var entities = await _repository.Get();
        return entities.Select(ToDto);
    }

    public async Task<CategoriaDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<CategoriaDto> Add(CategoriaInsertDto dto)
    {
        var nombre = dto.Nombre.Trim();
        await EnsureUniqueNombre(nombre, 0);

        var entity = new Categoria
        {
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion.Trim(),
        };

        await _repository.Add(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<CategoriaDto?> Update(int id, CategoriaUpdateDto dto)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        await EnsureUniqueNombre(dto.Nombre.Trim(), id);

        entity.Nombre = dto.Nombre.Trim();
        entity.Descripcion = dto.Descripcion.Trim();

        _repository.Update(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    public async Task<CategoriaDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity is null)
        {
            return null;
        }

        if (await _zapatoRepository.Any(x => x.CategoriaId == id))
        {
            throw new InvalidOperationException("No se puede eliminar porque tiene zapatos relacionados.");
        }

        _repository.Delete(entity);
        await _repository.Save();
        return ToDto(entity);
    }

    private async Task EnsureUniqueNombre(string nombre, int currentId)
    {
        if (await _repository.Any(x => x.Nombre == nombre && x.CategoriaId != currentId))
        {
            throw new InvalidOperationException("Ya existe un registro con ese nombre.");
        }
    }

    private static CategoriaDto ToDto(Categoria entity) => new()
    {
        CategoriaId = entity.CategoriaId,
        Nombre = entity.Nombre,
        Descripcion = entity.Descripcion,
    };
}
