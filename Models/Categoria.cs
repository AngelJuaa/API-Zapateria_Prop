using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zapateria.Models;

public class Categoria
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CategoriaId { get; set; }

    [Required]
    [MaxLength(30)]
    [Column(TypeName = "nvarchar(30)")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column(TypeName = "nvarchar(150)")]
    public string Descripcion { get; set; } = string.Empty;

    public virtual ICollection<Zapato> Zapatos { get; set; } = new List<Zapato>();
}
