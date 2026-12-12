using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace HumintasCris.Models;



public class Producto
{
    public int Id { get; set; }
    
    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;
    
    [Range(typeof(decimal), "0.01", "9999999999999999.99"), Precision(18, 2)]
    public decimal Precio { get; set; }
    
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    public int CategoriaId { get; set; }
    public virtual Categoria Categoria { get; set; } = null!;
}



