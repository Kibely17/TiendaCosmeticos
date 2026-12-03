using Microsoft.EntityFrameworkCore;
using TiendaCosmeticos.Domain.Entities;

namespace TiendaCosmeticos.Infrastructure.Context
{
    // Datos de arranque para que el sistema no abra vacio.
    public static class DatosIniciales
    {
        private static readonly DateTime Fecha = new DateTime(2026, 12, 1);

        public static void Sembrar(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Maquillaje", Detalle = "Bases, labiales, sombras y mascaras", Created = Fecha },
                new Categoria { Id = 2, Nombre = "Cuidado de la piel", Detalle = "Limpiadores, cremas y protectores solares", Created = Fecha },
                new Categoria { Id = 3, Nombre = "Cuidado del cabello", Detalle = "Shampoo, acondicionadores y tratamientos", Created = Fecha },
                new Categoria { Id = 4, Nombre = "Fragancias", Detalle = "Perfumes y colonias", Created = Fecha });

            modelBuilder.Entity<Marca>().HasData(
                new Marca { Id = 1, Nombre = "Maybelline", Pais = "Estados Unidos", Created = Fecha },
                new Marca { Id = 2, Nombre = "L'Oreal Paris", Pais = "Francia", Created = Fecha },
                new Marca { Id = 3, Nombre = "Nivea", Pais = "Alemania", Created = Fecha },
                new Marca { Id = 4, Nombre = "CeraVe", Pais = "Estados Unidos", Created = Fecha });

            modelBuilder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Mascara Lash Sensational", Precio = 650m, Stock = 24, MarcaId = 1, CategoriaId = 1, Created = Fecha },
                new Producto { Id = 2, Nombre = "Base Fit Me Matte", Precio = 780m, Stock = 18, MarcaId = 1, CategoriaId = 1, Created = Fecha },
                new Producto { Id = 3, Nombre = "Labial Color Riche", Precio = 690m, Stock = 30, MarcaId = 2, CategoriaId = 1, Created = Fecha },
                new Producto { Id = 4, Nombre = "Shampoo Elvive Reparacion Total", Precio = 420m, Stock = 40, MarcaId = 2, CategoriaId = 3, Created = Fecha },
                new Producto { Id = 5, Nombre = "Crema Nivea Soft 200 ml", Precio = 395m, Stock = 35, MarcaId = 3, CategoriaId = 2, Created = Fecha },
                new Producto { Id = 6, Nombre = "Limpiador Hidratante 236 ml", Precio = 1150m, Stock = 12, MarcaId = 4, CategoriaId = 2, Created = Fecha },
                new Producto { Id = 7, Nombre = "Locion Hidratante 473 ml", Precio = 1450m, Stock = 4, MarcaId = 4, CategoriaId = 2, Created = Fecha });

            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { Id = 1, Nombre = "Maria", Apellido = "Perez", Cedula = "001-1234567-8", Telefono = "809-555-0101", Correo = "maria.perez@correo.com", Created = Fecha },
                new Cliente { Id = 2, Nombre = "Carla", Apellido = "Rodriguez", Cedula = "402-7654321-0", Telefono = "829-555-0144", Created = Fecha });
        }
    }
}
