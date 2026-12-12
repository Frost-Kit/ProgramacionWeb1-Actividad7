namespace HumintasCris.DTOs;

// Salida Servicio 1
public record ProductoCatalogoDto(
    int Id,
    string Nombre, 
    decimal Precio, 
    int Stock, 
    string Categoria
);