using TiendaCosmeticos.Domain.Core;

namespace TiendaCosmeticos.Domain.Entities
{
    public class Categoria : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;

        public string? Detalle { get; set; }

        public ICollection<Producto> Productos { get; set; } = new List<Producto>();

        public Categoria()
        {
        }

        public Categoria(string nombre, string? detalle = null)
        {
            Nombre = nombre;
            Detalle = detalle;
        }

        public override string ObtenerDescripcion() => $"Categoria {Nombre}";
    }
}
