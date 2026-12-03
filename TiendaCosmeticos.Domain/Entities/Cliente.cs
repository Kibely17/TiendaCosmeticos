using TiendaCosmeticos.Domain.Core;

namespace TiendaCosmeticos.Domain.Entities
{
    public class Cliente : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Cedula { get; set; } = string.Empty;

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();

        public Cliente()
        {
        }

        public Cliente(string nombre, string apellido, string cedula)
        {
            Nombre = nombre;
            Apellido = apellido;
            Cedula = cedula;
        }

        public Cliente(string nombre, string apellido, string cedula, string? telefono, string? correo)
            : this(nombre, apellido, cedula)
        {
            Telefono = telefono;
            Correo = correo;
        }

        public string NombreCompleto => $"{Nombre} {Apellido}";

        public override string ObtenerDescripcion() => $"Cliente {NombreCompleto} (cedula {Cedula})";
    }
}
