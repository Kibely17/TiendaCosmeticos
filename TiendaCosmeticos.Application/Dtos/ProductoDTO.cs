namespace TiendaCosmeticos.Application.Dtos
{
    public class ProductoDTO
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public int MarcaId { get; set; }

        public string? MarcaNombre { get; set; }

        public int CategoriaId { get; set; }

        public string? CategoriaNombre { get; set; }
    }
}
