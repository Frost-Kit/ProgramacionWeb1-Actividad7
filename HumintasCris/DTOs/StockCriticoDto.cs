namespace HumintasCris.DTOs;

// Salida Servicio 3
public record StockCriticoDto(
    int ProductoId,
    string Nombre, 
    int StockActual
);
