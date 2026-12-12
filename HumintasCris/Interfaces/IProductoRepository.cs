using HumintasCris.DTOs;

namespace HumintasCris.Interfaces;

// Interfaces/IProductoRepository.cs
public interface IProductoRepository
{ 
    Task<IEnumerable<ProductoCatalogoDto>> BuscarCatalogoAsync(
        int? categoriaId, decimal? precioMax, bool? soloDisponibles, string? termino);
}