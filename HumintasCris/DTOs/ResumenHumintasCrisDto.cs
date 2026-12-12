namespace HumintasCris.DTOs;

// Salida Servicio 3
public record ResumenHumintasCrisDto(
    decimal IngresosTotales,
    int TotalPedidos,
    List<TopProductoDto> TopProductos,
    List<StockCriticoDto> AlertasStock
); 