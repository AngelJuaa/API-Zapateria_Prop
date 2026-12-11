using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zapateria.Models;

public class Inventario
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int InventarioId { get; set; }

    public int ZapatoId { get; set; }

    [Column(TypeName = "decimal(4,1)")]
    public decimal Talla { get; set; }

    public int Cantidad { get; set; }

    [Required]
    [MaxLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public string Ubicacion { get; set; } = string.Empty;

    [Column(TypeName = "date")]
    public DateOnly FechaIngreso { get; set; }

    [ForeignKey(nameof(ZapatoId))]
    public virtual Zapato Zapato { get; set; } = null!;

    public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
