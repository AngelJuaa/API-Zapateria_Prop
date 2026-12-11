using Zapateria.DTOs;

namespace Zapateria.Services;

public interface ITipoCambioService
{
    Task<PrecioUsdDto> ConvertirAUsd(ZapatoDto zapato);
}
