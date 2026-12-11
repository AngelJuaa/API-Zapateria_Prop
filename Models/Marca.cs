using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zapateria.Models;

public class Marca
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int MarcaId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column(TypeName = "nvarchar(50)")]
    public string Nombre { get; set; } = string.Empty;

    public int ProveedorId { get; set; }

    [ForeignKey(nameof(ProveedorId))]
    public virtual Proveedor Proveedor { get; set; } = null!;

    public virtual ICollection<Zapato> Zapatos { get; set; } = new List<Zapato>();
}
