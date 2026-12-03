using Microsoft.EntityFrameworkCore;
using TiendaCosmeticos.Domain.Entities;
using TiendaCosmeticos.Infrastructure.Context;

namespace TiendaCosmeticos.Infrastructure.Repositories
{
    public class VentaRepository : GenericRepository<Venta>
    {
        public VentaRepository(ApplicationDbContext context) : base(context)
        {
        }

        public IEnumerable<Venta> GetAllVentasConDetalle()
        {
            return _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Producto)
                .OrderByDescending(v => v.Fecha)
                .ToList();
        }

        public Venta? GetVentaConDetalle(int id)
        {
            return _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Producto)
                .FirstOrDefault(v => v.Id == id);
        }
    }
}
