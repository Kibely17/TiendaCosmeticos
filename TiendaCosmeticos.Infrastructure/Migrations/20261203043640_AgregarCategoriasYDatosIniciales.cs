using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TiendaCosmeticos.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCategoriasYDatosIniciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoriaId",
                table: "Productos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Detalle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Created", "Detalle", "Nombre", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bases, labiales, sombras y mascaras", "Maquillaje", null },
                    { 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Limpiadores, cremas y protectores solares", "Cuidado de la piel", null },
                    { 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shampoo, acondicionadores y tratamientos", "Cuidado del cabello", null },
                    { 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Perfumes y colonias", "Fragancias", null }
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "Apellido", "Cedula", "Correo", "Created", "Nombre", "Telefono", "Updated" },
                values: new object[,]
                {
                    { 1, "Perez", "001-1234567-8", "maria.perez@correo.com", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Maria", "809-555-0101", null },
                    { 2, "Rodriguez", "402-7654321-0", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carla", "829-555-0144", null }
                });

            migrationBuilder.InsertData(
                table: "Marcas",
                columns: new[] { "Id", "Created", "Nombre", "Pais", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Maybelline", "Estados Unidos", null },
                    { 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "L'Oreal Paris", "Francia", null },
                    { 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nivea", "Alemania", null },
                    { 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "CeraVe", "Estados Unidos", null }
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "CategoriaId", "Created", "MarcaId", "Nombre", "Precio", "Stock", "Updated" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Mascara Lash Sensational", 650m, 24, null },
                    { 2, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Base Fit Me Matte", 780m, 18, null },
                    { 3, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Labial Color Riche", 690m, 30, null },
                    { 4, 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Shampoo Elvive Reparacion Total", 420m, 40, null },
                    { 5, 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Crema Nivea Soft 200 ml", 395m, 35, null },
                    { 6, 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Limpiador Hidratante 236 ml", 1150m, 12, null },
                    { 7, 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Locion Hidratante 473 ml", 1450m, 4, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CategoriaId",
                table: "Productos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Nombre",
                table: "Categorias",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Categorias_CategoriaId",
                table: "Productos",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Categorias_CategoriaId",
                table: "Productos");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropIndex(
                name: "IX_Productos_CategoriaId",
                table: "Productos");

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "CategoriaId",
                table: "Productos");
        }
    }
}
