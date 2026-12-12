namespace HumintasCris.DTOs;

// Salida Servicio 3
public record PedidoConfirmadoDto(
    int PedidoId,
    DateTime Fecha,
    string Cliente, 
    decimal Total, 
    int TotalArticulos
);