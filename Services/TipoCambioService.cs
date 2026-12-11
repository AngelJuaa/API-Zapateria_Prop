using System.Text.Json;
using Zapateria.DTOs;

namespace Zapateria.Services;

public class TipoCambioService : ITipoCambioService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly HttpClient _httpClient;

    public TipoCambioService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PrecioUsdDto> ConvertirAUsd(ZapatoDto zapato)
    {
        var response = await _httpClient.GetAsync("rate/MXN/USD");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        var cambio = JsonSerializer.Deserialize<TipoCambioDto>(body, JsonOptions);
        if (cambio is null || cambio.Rate <= 0)
        {
            throw new HttpRequestException("La respuesta no contiene un tipo de cambio.");
        }

        return new PrecioUsdDto
        {
            ZapatoId = zapato.ZapatoId,
            Modelo = zapato.Modelo,
            PrecioMxn = zapato.Precio,
            PrecioUsd = Math.Round(zapato.Precio * cambio.Rate, 2),
            TipoCambio = cambio.Rate,
            Fecha = cambio.Date
        };
    }
}
