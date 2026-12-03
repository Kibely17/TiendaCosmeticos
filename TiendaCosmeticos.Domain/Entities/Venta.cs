using System.ComponentModel.DataAnnotations.Schema;
using TiendaCosmeticos.Domain.Core;

namespace TiendaCosmeticos.Domain.Entities
{
    public class Venta : BaseEntity
    {
        public int ClienteId { get; set; }

        public Cliente? Cliente { get; set; }

        public int ProductoId { get; set; }

        public Producto? Producto { get; set; }

        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioUnitario { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public DateTime Fecha { get; set; }

        public Venta()
        {
        }

        // Constructor que arma la venta a partir del producto: toma su precio
        // actual y calcula el total.
        public Venta(int clienteId, Producto producto, int cantidad)
        {
            ClienteId = clienteId;
            ProductoId = producto.Id;
            PrecioUnitario = producto.Precio;
            Fecha = DateTime.Now;
            CalcularTotal(cantidad);
        }

        // Sobrecarga: recalcula con la cantidad que ya tiene o con una nueva.
        public void CalcularTotal() => Total = PrecioUnitario * Cantidad;

        public void CalcularTotal(int nuevaCantidad)
        {
            Cantidad = nuevaCantidad;
            CalcularTotal();
        }

        public override string ObtenerDescripcion() => $"Venta #{Id} - {Cantidad} unidad(es) - RD$ {Total:N2}";
    }
}
