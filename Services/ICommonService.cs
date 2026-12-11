namespace Zapateria.Services;

public interface ICommonService<TDto, TInsertDto, TUpdateDto>
{
    Task<IEnumerable<TDto>> Get();
    Task<TDto?> GetById(int id);
    Task<TDto> Add(TInsertDto dto);
    Task<TDto?> Update(int id, TUpdateDto dto);
    Task<TDto?> Delete(int id);
}
