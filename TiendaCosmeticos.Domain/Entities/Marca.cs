using TiendaCosmeticos.Domain.Core;

namespace TiendaCosmeticos.Domain.Entities
{
    public class Marca : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;

        public string? Pais { get; set; }

        public ICollection<Producto> Productos { get; set; } = new List<Producto>();

        public Marca()
        {
        }

        public Marca(string nombre, string? pais = null)
        {
            Nombre = nombre;
            Pais = pais;
        }

        public override string ObtenerDescripcion() =>
            string.IsNullOrWhiteSpace(Pais) ? $"Marca {Nombre}" : $"Marca {Nombre} ({Pais})";
    }
}
