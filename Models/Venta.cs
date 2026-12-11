using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zapateria.Models;

public class Venta
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int VentaId { get; set; }

    public int InventarioId { get; set; }

    public int Cantidad { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecioUnitario { get; set; }

    [Column(TypeName = "date")]
    public DateOnly FechaVenta { get; set; }

    [Required]
    [MaxLength(50)]
    [Column(TypeName = "nvarchar(50)")]
    public string NombreCliente { get; set; } = string.Empty;

    [ForeignKey(nameof(InventarioId))]
    public virtual Inventario Inventario { get; set; } = null!;
}
