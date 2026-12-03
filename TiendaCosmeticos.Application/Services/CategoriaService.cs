using TiendaCosmeticos.Application.Core;
using TiendaCosmeticos.Application.Dtos;
using TiendaCosmeticos.Domain.Entities;
using TiendaCosmeticos.Infrastructure.Repositories;

namespace TiendaCosmeticos.Application.Services
{
    public class CategoriaService
    {
        private readonly UnitOfWork _unitOfWork;

        public CategoriaService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public ApiResponse<IEnumerable<CategoriaDTO>> GetAllCategorias()
        {
            var productos = _unitOfWork.Productos.GetAll().ToList();
            var categorias = _unitOfWork.Categorias.GetAll()
                .OrderBy(c => c.Nombre)
                .Select(c => Mapear(c, productos.Count(p => p.CategoriaId == c.Id)));
            return ApiResponse<IEnumerable<CategoriaDTO>>.SuccessResponse(categorias);
        }

        public ApiResponse<CategoriaDTO> GetCategoriaById(int id)
        {
            var categoria = _unitOfWork.Categorias.GetById(id);
            if (categoria == null)
                return ApiResponse<CategoriaDTO>.ErrorResponse("Categoria no encontrada.", 404);

            var cantidad = _unitOfWork.Productos.GetAll(p => p.CategoriaId == id).Count();
            return ApiResponse<CategoriaDTO>.SuccessResponse(Mapear(categoria, cantidad));
        }

        public ApiResponse<CategoriaDTO> CreateCategoria(CreateCategoriaDTO request)
        {
            var error = Validar(request.Nombre, null);
            if (error != null)
                return ApiResponse<CategoriaDTO>.ErrorResponse(error);

            var nueva = new Categoria(request.Nombre.Trim(), request.Detalle);

            _unitOfWork.Categorias.Create(nueva);
            _unitOfWork.Complete();

            return ApiResponse<CategoriaDTO>.SuccessResponse(Mapear(nueva, 0), "Categoria creada.", 201);
        }

        public ApiResponse<bool> UpdateCategoria(int id, UpdateCategoriaDTO request)
        {
            var categoria = _unitOfWork.Categorias.GetById(id);
            if (categoria == null)
                return ApiResponse<bool>.ErrorResponse("Categoria no encontrada.", 404);

            var error = Validar(request.Nombre, id);
            if (error != null)
                return ApiResponse<bool>.ErrorResponse(error);

            categoria.Nombre = request.Nombre.Trim();
            categoria.Detalle = request.Detalle;

            _unitOfWork.Categorias.Update(categoria);
            _unitOfWork.Complete();

            return ApiResponse<bool>.SuccessResponse(true, "Categoria actualizada.");
        }

        public ApiResponse<bool> DeleteCategoria(int id)
        {
            var categoria = _unitOfWork.Categorias.GetById(id);
            if (categoria == null)
                return ApiResponse<bool>.ErrorResponse("Categoria no encontrada.", 404);

            if (_unitOfWork.Categorias.TieneProductos(id))
                return ApiResponse<bool>.ErrorResponse("No se puede eliminar la categoria porque tiene productos asociados.");

            _unitOfWork.Categorias.Delete(categoria);
            _unitOfWork.Complete();

            return ApiResponse<bool>.SuccessResponse(true, $"{categoria.ObtenerDescripcion()} eliminada.");
        }

        private string? Validar(string nombre, int? idActual)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return "El nombre de la categoria es obligatorio.";
            var limpio = nombre.Trim();
            if (_unitOfWork.Categorias.Exists(c => c.Nombre == limpio && c.Id != (idActual ?? 0)))
                return "Ya existe una categoria con ese nombre.";
            return null;
        }

        private static CategoriaDTO Mapear(Categoria c, int cantidadProductos) => new CategoriaDTO
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Detalle = c.Detalle,
            CantidadProductos = cantidadProductos
        };
    }
}
