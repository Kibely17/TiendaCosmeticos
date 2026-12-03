using TiendaCosmeticos.Application.Core;
using TiendaCosmeticos.Application.Dtos;
using TiendaCosmeticos.Domain.Entities;
using TiendaCosmeticos.Infrastructure.Repositories;

namespace TiendaCosmeticos.Application.Services
{
    public class ProductoService
    {
        private readonly UnitOfWork _unitOfWork;

        public ProductoService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public ApiResponse<IEnumerable<ProductoDTO>> GetAllProductos()
        {
            var productos = _unitOfWork.Productos.GetAllProductosWithMarca().Select(Mapear);
            return ApiResponse<IEnumerable<ProductoDTO>>.SuccessResponse(productos);
        }

        // Sobrecarga: listado filtrado por texto.
        public ApiResponse<IEnumerable<ProductoDTO>> GetAllProductos(string buscar)
        {
            if (string.IsNullOrWhiteSpace(buscar))
                return GetAllProductos();

            var productos = _unitOfWork.Productos.GetAllProductosWithMarca(buscar.Trim()).Select(Mapear);
            return ApiResponse<IEnumerable<ProductoDTO>>.SuccessResponse(productos);
        }

        // Sobrecarga: listado filtrado por categoria.
        public ApiResponse<IEnumerable<ProductoDTO>> GetAllProductos(int categoriaId)
        {
            if (_unitOfWork.Categorias.GetById(categoriaId) == null)
                return ApiResponse<IEnumerable<ProductoDTO>>.ErrorResponse("Categoria no encontrada.", 404);

            var productos = _unitOfWork.Productos.GetAllProductosWithMarca(categoriaId).Select(Mapear);
            return ApiResponse<IEnumerable<ProductoDTO>>.SuccessResponse(productos);
        }

        public ApiResponse<ProductoDTO> GetProductoById(int id)
        {
            var producto = _unitOfWork.Productos.GetProductoWithMarca(id);
            if (producto == null)
                return ApiResponse<ProductoDTO>.ErrorResponse("Producto no encontrado.", 404);

            return ApiResponse<ProductoDTO>.SuccessResponse(Mapear(producto));
        }

        public ApiResponse<ProductoDTO> CreateProducto(CreateProductoDTO request)
        {
            var error = Validar(request.Nombre, request.Precio, request.Stock, request.MarcaId, request.CategoriaId);
            if (error != null)
                return ApiResponse<ProductoDTO>.ErrorResponse(error);

            var nuevo = new Producto(request.Nombre.Trim(), request.Precio, request.Stock, request.MarcaId, request.CategoriaId);

            _unitOfWork.Productos.Create(nuevo);
            _unitOfWork.Complete();

            var creado = _unitOfWork.Productos.GetProductoWithMarca(nuevo.Id)!;
            return ApiResponse<ProductoDTO>.SuccessResponse(Mapear(creado), "Producto creado.", 201);
        }

        public ApiResponse<bool> UpdateProducto(int id, UpdateProductoDTO request)
        {
            var producto = _unitOfWork.Productos.GetById(id);
            if (producto == null)
                return ApiResponse<bool>.ErrorResponse("Producto no encontrado.", 404);

            var error = Validar(request.Nombre, request.Precio, request.Stock, request.MarcaId, request.CategoriaId);
            if (error != null)
                return ApiResponse<bool>.ErrorResponse(error);

            producto.Nombre = request.Nombre.Trim();
            producto.Precio = request.Precio;
            producto.Stock = request.Stock;
            producto.MarcaId = request.MarcaId;
            producto.CategoriaId = request.CategoriaId;

            _unitOfWork.Productos.Update(producto);
            _unitOfWork.Complete();

            return ApiResponse<bool>.SuccessResponse(true, "Producto actualizado.");
        }

        public ApiResponse<bool> DeleteProducto(int id)
        {
            var producto = _unitOfWork.Productos.GetById(id);
            if (producto == null)
                return ApiResponse<bool>.ErrorResponse("Producto no encontrado.", 404);

            if (_unitOfWork.Ventas.Exists(v => v.ProductoId == id))
                return ApiResponse<bool>.ErrorResponse("No se puede eliminar el producto porque tiene ventas registradas.");

            _unitOfWork.Productos.Delete(producto);
            _unitOfWork.Complete();

            return ApiResponse<bool>.SuccessResponse(true, $"{producto.ObtenerDescripcion()} eliminado.");
        }

        private string? Validar(string nombre, decimal precio, int stock, int marcaId, int categoriaId)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return "El nombre del producto es obligatorio.";
            if (precio <= 0) return "El precio debe ser mayor que cero.";
            if (stock < 0) return "El stock no puede ser negativo.";
            if (_unitOfWork.Marcas.GetById(marcaId) == null) return "La marca indicada no existe.";
            if (_unitOfWork.Categorias.GetById(categoriaId) == null) return "La categoria indicada no existe.";
            return null;
        }

        private static ProductoDTO Mapear(Producto p) => new ProductoDTO
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Precio = p.Precio,
            Stock = p.Stock,
            MarcaId = p.MarcaId,
            MarcaNombre = p.Marca?.Nombre,
            CategoriaId = p.CategoriaId,
            CategoriaNombre = p.Categoria?.Nombre
        };
    }
}
