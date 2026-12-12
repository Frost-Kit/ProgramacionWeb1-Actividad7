using HumintasCris.Models;
using Microsoft.EntityFrameworkCore;

namespace HumintasCris.Data;

public class HumintasCrisDbContext(DbContextOptions<HumintasCrisDbContext> options) : DbContext(options)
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
            
            entity.HasData(
                new Categoria { Id = 1, Nombre = "Comidas" },
                new Categoria { Id = 2, Nombre = "Bebidas" }
            );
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

            // entity.HasOne(d => d.Categoria).WithMany(p => p.Productos)
            //     .HasForeignKey(d => d.CategoriaId)
            //     .OnDelete(DeleteBehavior.Restrict)
            //     .HasConstraintName("fk_producto_categoria");
            
            entity.HasData(
                new Producto
                {
                    Id = 1, Nombre = "Huminta Hervida", CategoriaId = 1,
                    Precio = 3.5m, Stock = 50
                },
                new Producto
                {
                    Id = 2, Nombre = "Refresco de Pelón", CategoriaId = 2,
                    Precio = 1.5m, Stock = 25
                },
                new Producto
                {
                    Id = 3, Nombre = "Refresco de Linaza", CategoriaId = 2,
                    Precio = 1.5m, Stock = 3
                },
                new Producto
                {
                    Id = 4, Nombre = "Huminta al Horno", CategoriaId = 1,
                    Precio = 4.0m, Stock = 5
                }
            );
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pedido_pkey");
            entity.ToTable("Pedidos");
            entity.HasIndex(e => e.Fecha, "pedido_fecha_key");
            
            entity.HasData(
                new Pedido
                {
                    Id = 1, ClienteEmail = "cris@gmail.com", 
                    ClienteNombre = "Cristofer Mendez", 
                    Fecha = new DateTime(2026, 11, 11, 09, 30, 0, DateTimeKind.Utc),
                    Total = 5.0m
                },
                new Pedido
                {
                    Id = 2, ClienteEmail = "Maria@gmail.com", 
                    ClienteNombre = "Maria Juarez", 
                    Fecha = new DateTime(2026, 11, 11, 10, 0, 0, DateTimeKind.Utc),
                    Total = 35.0m
                },
                new Pedido
                {
                    Id = 3, ClienteEmail = "lucSky@gmail.com", 
                    ClienteNombre = "Luk CaminaCielos", 
                    Fecha = new DateTime(2026, 11, 11, 10, 15, 0, DateTimeKind.Utc),
                    Total = 5.5m
                }
            );
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("detalle_pkey");
            entity.ToTable("DetallePedido");

            entity.HasData(
                new DetallePedido
                {
                  Id = 1, PedidoId = 1, ProductoId = 1, PrecioUnitario = 3.5m, Cantidad = 1, Subtotal = 3.5m
                },
                new DetallePedido
                {
                    Id = 2, PedidoId = 1, ProductoId = 2, PrecioUnitario = 1.5m, Cantidad = 1, Subtotal = 1.5m
                },
                new DetallePedido
                {
                    Id = 3, PedidoId = 2, ProductoId = 1, PrecioUnitario = 3.5m, Cantidad = 10, Subtotal = 35.0m
                },
                new DetallePedido
                {
                    Id = 4, PedidoId = 3, ProductoId = 4, PrecioUnitario = 4.0m, Cantidad = 1, Subtotal = 4.0m
                },
                new DetallePedido
                {
                    Id = 5, PedidoId = 3, ProductoId = 2, PrecioUnitario = 1.5m, Cantidad = 1, Subtotal = 1.5m
                }
            );
        });
    }
}