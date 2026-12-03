namespace TiendaCosmeticos.Application.Dtos
{
    public class CategoriaDTO
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Detalle { get; set; }

        public int CantidadProductos { get; set; }
    }
}
