namespace Zapateria.DTOs;

public class VentaDto
{
    public int VentaId { get; set; }
    public int InventarioId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public DateOnly FechaVenta { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
}
