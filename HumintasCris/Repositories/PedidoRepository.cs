using HumintasCris.DTOs;
using HumintasCris.Interfaces;

namespace HumintasCris.Repositories;

public class PedidoRepository : IPedidoRepository
{
    public Task<(bool Exito, string Error, int CodigoHttp, PedidoConfirmadoDto? Resultado)> ProcesarPedidoAsync(CrearPedidoDto dto)
    {
        throw new NotImplementedException();
    }

    public Task<ResumenEcommerceDto> ObtenerResumenAnaliticoAsync()
    {
        throw new NotImplementedException();
    }
}