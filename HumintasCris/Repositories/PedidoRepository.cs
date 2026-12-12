using HumintasCris.Data;
using HumintasCris.DTOs;
using HumintasCris.Interfaces;
using HumintasCris.Models;

namespace HumintasCris.Repositories;

public class PedidoRepository(HumintasCrisDbContext context) : IPedidoRepository
{
    public async Task<(bool Exito, string Error, int CodigoHttp, PedidoConfirmadoDto? Resultado)> ProcesarPedidoAsync(CrearPedidoDto dto)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var nuevoPedido = new Pedido
            {
                ClienteNombre = dto.ClienteNombre,
                ClienteEmail = dto.ClienteEmail,
                Fecha = DateTime.UtcNow,
                Total = 0m
            };

            var totalArticulos = 0;

            foreach (var detalle in dto.Items)
            {
                var producto = await context.Productos.FindAsync(detalle.ProductoId);

                if (producto == null)
                {
                    return (false, $"El producto con ID:{detalle.ProductoId} no fue encontrado", 404, null);
                }

                if (producto.Stock < detalle.Cantidad)
                {
                    return (false, $"No hay suficiente stock de {producto.Nombre}", 409, null);
                }

                var subtotal = detalle.Cantidad * producto.Precio;

                producto.Stock -= detalle.Cantidad;
                nuevoPedido.Total += subtotal;
                totalArticulos += detalle.Cantidad;

                nuevoPedido.Detalles.Add(new DetallePedido
                {
                    ProductoId = producto.Id,
                    PrecioUnitario = producto.Precio,
                    Cantidad = detalle.Cantidad,
                    Subtotal = subtotal
                });
            }

            await context.Pedidos.AddAsync(nuevoPedido);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            var resultado = new PedidoConfirmadoDto(
                PedidoId: nuevoPedido.Id,
                Fecha: nuevoPedido.Fecha,
                Cliente: nuevoPedido.ClienteNombre,
                Total: nuevoPedido.Total,
                TotalArticulos: totalArticulos
            );

            return (true, string.Empty, 201, resultado);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return (false, $"Ocurrió un error al procesar el pedido: {ex.Message}", 500, null);
        }
    }

    public Task<ResumenHumintasCrisDto> ObtenerResumenAnaliticoAsync()
    {
        throw new NotImplementedException();
    }
}