using Microsoft.EntityFrameworkCore;
using MVCPeliculas.Models;

namespace MVCPeliculas.Data;

public class PeliculasDbContext : DbContext
{
    public PeliculasDbContext(DbContextOptions<PeliculasDbContext> options) : base(options)
    {
    }

    public DbSet<Pelicula> Peliculas { get; set; } = default!;
    public DbSet<Genero> Generos { get; set; } = default!;
}
