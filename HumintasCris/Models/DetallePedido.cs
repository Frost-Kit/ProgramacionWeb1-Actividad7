using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace HumintasCris.Models;

public class DetallePedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public virtual Pedido Pedido { get; set; } = null!;
    public int ProductoId { get; set; }
    public virtual Producto Producto { get; set; } = null!;
    
    [Range(0, int.MaxValue)]
    public int Cantidad { get; set; }
    
    [Range(typeof(decimal), "0.01", "9999999999999999.99"), Precision(18, 2)]
    public decimal PrecioUnitario { get; set; }
    [Precision(18, 2)] 
    public decimal Subtotal { get; set; }
} 