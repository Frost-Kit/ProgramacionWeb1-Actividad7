using HumintasCris.Data;
using HumintasCris.DTOs;
using HumintasCris.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HumintasCris.Repositories;

// Repositories/ProductoRepository.cs
public class ProductoRepository : IProductoRepository
{
    private readonly HumintasCrisDbContext _context;
    public ProductoRepository(HumintasCrisDbContext context) =>
        _context = context;

    public async Task<IEnumerable<ProductoCatalogoDto>>
        BuscarCatalogoAsync(
            int? categoriaId, decimal? precioMax, bool? soloDisponibles,
            string? termino)
    {
        var query = _context.Productos.AsNoTracking().Include(p =>
            p.Categoria).AsQueryable();

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId ==
                                     categoriaId.Value);

        if (precioMax.HasValue)
            query = query.Where(p => p.Precio <= precioMax.Value);

        if (soloDisponibles == true)
            query = query.Where(p => p.Stock > 0);

        if (!string.IsNullOrWhiteSpace(termino))
            query = query.Where(p => EF.Functions.ILike(p.Nombre,
                $"%{termino}%")); // Use .Contains() si usa SQL Server/SQLite

        return await query
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoCatalogoDto(p.Id, p.Nombre,
                p.Precio, p.Stock, p.Categoria.Nombre))
            .ToListAsync();
    }
}