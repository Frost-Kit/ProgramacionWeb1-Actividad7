using HumintasCris.DTOs;

namespace HumintasCris.Interfaces;

public interface IPedidoRepository
{
    Task<(bool Exito, string Error, int CodigoHttp,
        PedidoConfirmadoDto? Resultado)> ProcesarPedidoAsync(CrearPedidoDto dto);
    Task<ResumenEcommerceDto> ObtenerResumenAnaliticoAsync();
} 