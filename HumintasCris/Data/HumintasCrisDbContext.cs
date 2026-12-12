using HumintasCris.Models;
using Microsoft.EntityFrameworkCore;

namespace HumintasCris.Data;

public class HumintasCrisDbContext : DbContext
{
    public virtual DbSet<Categoria> Categoria { get; set; }
    public virtual DbSet<Producto> Productos { get; set; }
    public virtual DbSet<Pedido> Pedidos { get; set; }
    public virtual DbSet<DetallePedido> DetallesPedidos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("categoria_pkey");

            entity.ToTable("Categorias");

            entity.HasIndex(e => e.Nombre, "categoria_nombre_key").IsUnique();

            entity.Property(e => e.Nombre)
                .HasMaxLength(60);
        });
        
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("producto_pkey");

            entity.ToTable("Productos");

            entity.HasIndex(e => e.Nombre, "producto_nombre_key").IsUnique();
            
            entity.Property(e => e.Nombre)
                .HasMaxLength(100);
            entity.Property(e => e.Precio)
                .HasPrecision(18, 2);

            entity.HasOne(d => d.Categoria).WithMany(p => p.Productos)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_producto_categoria");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pedido_pkey");
            entity.ToTable("Pedidos");
            entity.HasIndex(e => e.Fecha, "pedido_fecha_key").IsUnique();
            
            
        });
    }
}