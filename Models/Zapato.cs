using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zapateria.Models;

public class Zapato
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ZapatoId { get; set; }

    [Required]
    [MaxLength(60)]
    [Column(TypeName = "nvarchar(60)")]
    public string Modelo { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    [Column(TypeName = "nvarchar(30)")]
    public string Color { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Precio { get; set; }

    public int MarcaId { get; set; }

    public int CategoriaId { get; set; }

    [ForeignKey(nameof(MarcaId))]
    public virtual Marca Marca { get; set; } = null!;

    [ForeignKey(nameof(CategoriaId))]
    public virtual Categoria Categoria { get; set; } = null!;

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();
}
