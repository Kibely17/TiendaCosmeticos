namespace TiendaCosmeticos.Domain.Core
{
    // Clase abstracta: no se puede instanciar sola, solo sirve de base
    // para las entidades del sistema (Marca, Categoria, Producto, Cliente, Venta).
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        public DateTime Created { get; set; }

        public DateTime? Updated { get; set; }

        // Metodo abstracto: cada entidad derivada decide como se describe a si misma.
        public abstract string ObtenerDescripcion();
    }
}
