using HumintasCris.DTOs;
using HumintasCris.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HumintasCris.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosApiController(IPedidoRepository repo) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CrearPedido([FromBody] CrearPedidoDto pedidoDto)
    {
        var (exito, error, codigoHttp, resultado) = await repo.ProcesarPedidoAsync(pedidoDto);

        return exito ? StatusCode(codigoHttp, resultado) : StatusCode(codigoHttp, new { mensaje = error });
    }
}