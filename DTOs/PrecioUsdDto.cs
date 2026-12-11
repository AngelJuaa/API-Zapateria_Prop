namespace Zapateria.DTOs;

public class PrecioUsdDto
{
    public int ZapatoId { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public decimal PrecioMxn { get; set; }
    public decimal PrecioUsd { get; set; }
    public decimal TipoCambio { get; set; }
    public DateOnly Fecha { get; set; }
}
