using TiendaCosmeticos.Domain.Entities;
using TiendaCosmeticos.Infrastructure.Context;

namespace TiendaCosmeticos.Infrastructure.Repositories
{
    public class CategoriaRepository : GenericRepository<Categoria>
    {
        public CategoriaRepository(ApplicationDbContext context) : base(context)
        {
        }

        public bool TieneProductos(int categoriaId)
        {
            return _context.Productos.Any(p => p.CategoriaId == categoriaId);
        }
    }
}
