using System.ComponentModel.DataAnnotations.Schema;
using TiendaCosmeticos.Domain.Core;

namespace TiendaCosmeticos.Domain.Entities
{
    public class Producto : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public int MarcaId { get; set; }

        public Marca? Marca { get; set; }

        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }

        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();

        public Producto()
        {
        }

        public Producto(string nombre, decimal precio, int stock, int marcaId, int categoriaId)
        {
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
            MarcaId = marcaId;
            CategoriaId = categoriaId;
        }

        // Sobrecarga: sin parametros dice si queda al menos una unidad,
        // con cantidad dice si alcanza para esa venta.
        public bool TieneStock() => Stock > 0;

        public bool TieneStock(int cantidad) => Stock >= cantidad;

        public override string ObtenerDescripcion() => $"Producto {Nombre} - RD$ {Precio:N2}";
    }
}
