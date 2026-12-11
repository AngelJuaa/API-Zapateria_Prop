using Microsoft.EntityFrameworkCore;

namespace Zapateria.Models;

public class StoreContext : DbContext
{
    public StoreContext(DbContextOptions<StoreContext> options) : base(options)
    {
    }

    public DbSet<Proveedor> Proveedores { get; set; } = null!;
    public DbSet<Marca> Marcas { get; set; } = null!;
    public DbSet<Categoria> Categorias { get; set; } = null!;
    public DbSet<Zapato> Zapatos { get; set; } = null!;
    public DbSet<Inventario> Inventarios { get; set; } = null!;
    public DbSet<Venta> Ventas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Marca>()
            .HasOne(x => x.Proveedor)
            .WithMany(x => x.Marcas)
            .HasForeignKey(x => x.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Marca>()
            .HasIndex(x => x.Nombre)
            .IsUnique();

        modelBuilder.Entity<Categoria>()
            .HasIndex(x => x.Nombre)
            .IsUnique();

        modelBuilder.Entity<Zapato>()
            .HasOne(x => x.Marca)
            .WithMany(x => x.Zapatos)
            .HasForeignKey(x => x.MarcaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Zapato>()
            .HasOne(x => x.Categoria)
            .WithMany(x => x.Zapatos)
            .HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Inventario>()
            .HasOne(x => x.Zapato)
            .WithMany(x => x.Inventarios)
            .HasForeignKey(x => x.ZapatoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasOne(x => x.Inventario)
            .WithMany(x => x.Ventas)
            .HasForeignKey(x => x.InventarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
