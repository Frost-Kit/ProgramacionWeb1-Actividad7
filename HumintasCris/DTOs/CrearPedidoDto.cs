using System.ComponentModel.DataAnnotations;

namespace HumintasCris.DTOs;

// Entrada Servicio 2 
public record CrearPedidoDto(
    [Required, StringLength(100)] string ClienteNombre,
    [Required, EmailAddress] string ClienteEmail,
    [Required, MinLength(1)] List<ItemPedidoRequestDto> Items
);