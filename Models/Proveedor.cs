using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zapateria.Models;

public class Proveedor
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ProveedorId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column(TypeName = "nvarchar(50)")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column(TypeName = "nvarchar(50)")]
    public string Pais { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    [Column(TypeName = "varchar(15)")]
    public string Telefono { get; set; } = string.Empty;

    public virtual ICollection<Marca> Marcas { get; set; } = new List<Marca>();
}
