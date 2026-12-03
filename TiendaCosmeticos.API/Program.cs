using Microsoft.EntityFrameworkCore;
using TiendaCosmeticos.Domain.Entities;
using TiendaCosmeticos.Infrastructure.Context;
using TiendaCosmeticos.Infrastructure.Repositories;
using TiendaCosmeticos.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddTransient<MarcaRepository>();
builder.Services.AddTransient<CategoriaRepository>();
builder.Services.AddTransient<ProductoRepository>();

builder.Services.AddTransient<GenericRepository<Cliente>>();
builder.Services.AddTransient<VentaRepository>();

builder.Services.AddTransient<UnitOfWork>();

builder.Services.AddTransient<MarcaService>();
builder.Services.AddTransient<CategoriaService>();
builder.Services.AddTransient<ProductoService>();
builder.Services.AddTransient<ClienteService>();
builder.Services.AddTransient<VentaService>();

// El frontend (React) corre en otro puerto y necesita permiso para llamar al API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(builder.Configuration.GetSection("Frontend:Origins").Get<string[]>() ?? new[] { "http://localhost:5173" })
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
