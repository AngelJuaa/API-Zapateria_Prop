namespace Zapateria.DTOs;

public class ZapatoDto
{
    public int ZapatoId { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int MarcaId { get; set; }
    public int CategoriaId { get; set; }
}
