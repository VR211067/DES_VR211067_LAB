using Microsoft.EntityFrameworkCore;
using MVCPeliculas.Models;

namespace MVCPeliculas.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PeliculasDbContext>();

        await context.Database.MigrateAsync();

        if (!await context.Generos.AnyAsync())
        {
            context.Generos.AddRange(
                new Genero { Nombre = "Accion" },
                new Genero { Nombre = "Comedia" },
                new Genero { Nombre = "Drama" },
                new Genero { Nombre = "Ciencia Ficcion" },
                new Genero { Nombre = "Animacion" }
            );

            await context.SaveChangesAsync();
        }

        if (!await context.Peliculas.AnyAsync())
        {
            var generos = await context.Generos
                .OrderBy(g => g.Id)
                .Take(5)
                .ToListAsync();

            if (generos.Count >= 5)
            {
                context.Peliculas.AddRange(
                    new Pelicula
                    {
                        Titulo = "Matrix",
                        FechaLanzamiento = new DateTime(1999, 3, 31),
                        Precio = 4.99m,
                        Director = "Wachowski",
                        GeneroId = generos[3].Id
                    },
                    new Pelicula
                    {
                        Titulo = "Toy Story",
                        FechaLanzamiento = new DateTime(1995, 11, 22),
                        Precio = 3.99m,
                        Director = "Lasseter",
                        GeneroId = generos[4].Id
                    },
                    new Pelicula
                    {
                        Titulo = "Gladiador",
                        FechaLanzamiento = new DateTime(2000, 5, 5),
                        Precio = 5.99m,
                        Director = "Scott",
                        GeneroId = generos[0].Id
                    },
                    new Pelicula
                    {
                        Titulo = "Parasitos",
                        FechaLanzamiento = new DateTime(2019, 5, 30),
                        Precio = 6.99m,
                        Director = "Bong",
                        GeneroId = generos[2].Id
                    },
                    new Pelicula
                    {
                        Titulo = "La Mascara",
                        FechaLanzamiento = new DateTime(1994, 7, 29),
                        Precio = 2.99m,
                        Director = "Russell",
                        GeneroId = generos[1].Id
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}
