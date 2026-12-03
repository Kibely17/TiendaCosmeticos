using Microsoft.EntityFrameworkCore;
using TiendaCosmeticos.Domain.Entities;
using TiendaCosmeticos.Infrastructure.Context;

namespace TiendaCosmeticos.Infrastructure.Repositories
{
    public class ProductoRepository : GenericRepository<Producto>
    {
        public ProductoRepository(ApplicationDbContext context) : base(context)
        {
        }

        private IQueryable<Producto> ConDetalle()
        {
            return _context.Productos
                .Include(p => p.Marca)
                .Include(p => p.Categoria);
        }

        public IEnumerable<Producto> GetAllProductosWithMarca()
        {
            return ConDetalle().OrderBy(p => p.Nombre).ToList();
        }

        // Sobrecarga: busca por texto en el nombre del producto o de la marca.
        public IEnumerable<Producto> GetAllProductosWithMarca(string buscar)
        {
            return ConDetalle()
                .Where(p => p.Nombre.Contains(buscar) || p.Marca!.Nombre.Contains(buscar))
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        // Sobrecarga: solo los productos de una categoria.
        public IEnumerable<Producto> GetAllProductosWithMarca(int categoriaId)
        {
            return ConDetalle()
                .Where(p => p.CategoriaId == categoriaId)
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        public Producto? GetProductoWithMarca(int id)
        {
            return ConDetalle().FirstOrDefault(p => p.Id == id);
        }
    }
}
