using HumintasCris.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HumintasCris.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosApiController(IProductoRepository repo) : ControllerBase
{
    // SERVICIO 1: GET/api/productos/buscar?categoriaId=1&precioMax=100&soloDisponibles=true
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(
        [FromQuery] int? categoriaId,
        [FromQuery] decimal? precioMax, 
        [FromQuery] bool? soloDisponibles,
        [FromQuery] string? termino)
    {
        var resultado = await repo.BuscarCatalogoAsync(categoriaId, precioMax, soloDisponibles, termino);
        return Ok(resultado);
    }
} 