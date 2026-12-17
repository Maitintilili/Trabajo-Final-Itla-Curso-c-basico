using Microsoft.EntityFrameworkCore;
using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        var categoryNames = new[] { "Abarrotes", "Bebidas", "Limpieza" };
        foreach (var name in categoryNames)
        {
            if (!await context.Categorias.AnyAsync(category => category.Nombre == name))
                context.Categorias.Add(new Categoria { Nombre = name, Descripcion = $"Categoría de ejemplo: {name}" });
        }
        await context.SaveChangesAsync();

        if (!await context.Clientes.AnyAsync())
        {
            context.Clientes.Add(new Cliente
            {
                Nombre = "Cliente de prueba",
                Cedula = "00000000000",
                Telefono = "8095550100",
                Correo = "demo@example.com"
            });
            await context.SaveChangesAsync();
        }

        var sampleProducts = new (string Name, string Category, decimal Price, int Stock)[]
        {
            ("Arroz (ejemplo)", "Abarrotes", 65.00m, 25),
            ("Agua (ejemplo)", "Bebidas", 35.00m, 18),
            ("Jabón (ejemplo)", "Limpieza", 55.00m, 12)
        };

        foreach (var sample in sampleProducts)
        {
            if (await context.Productos.AnyAsync(product => product.Nombre == sample.Name))
                continue;

            var category = await context.Categorias.FirstAsync(item => item.Nombre == sample.Category);
            context.Productos.Add(new Producto
            {
                Nombre = sample.Name,
                CategoriaId = category.Id,
                Precio = sample.Price,
                Stock = sample.Stock
            });
        }
        await context.SaveChangesAsync();
    }
}
