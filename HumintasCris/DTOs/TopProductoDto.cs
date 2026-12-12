namespace HumintasCris.DTOs;

// Salida Servicio 3
public record TopProductoDto(
    int ProductoId,
    string Nombre,
    int CantidadVendida,
    decimal IngresoGenerado
);
