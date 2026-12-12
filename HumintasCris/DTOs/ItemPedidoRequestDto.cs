using System.ComponentModel.DataAnnotations;

namespace HumintasCris.DTOs;

// Entrada Servicio 2 
public record ItemPedidoRequestDto(
    [Required] int ProductoId,
    [Range(1, 1000)] int Cantidad
);