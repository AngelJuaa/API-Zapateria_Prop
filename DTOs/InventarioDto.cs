namespace Zapateria.DTOs;

public class InventarioDto
{
    public int InventarioId { get; set; }
    public int ZapatoId { get; set; }
    public decimal Talla { get; set; }
    public int Cantidad { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
    public DateOnly FechaIngreso { get; set; }
}
