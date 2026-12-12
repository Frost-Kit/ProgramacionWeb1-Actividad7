using HumintasCris.DTOs;
using HumintasCris.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HumintasCris.Controllers;

[ApiController]
[Route("api/reportes")]
public class ReportesApiController(IPedidoRepository repoPedidos, IProductoRepository repoProducto) : ControllerBase
{
    [HttpGet("consultar")]
    public async Task<IActionResult> GetReport()
    {
        var resumenNuevo = await repoPedidos.ObtenerResumenAnaliticoAsync();
        return Ok(resumenNuevo);
    }
}