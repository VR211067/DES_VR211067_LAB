using Microsoft.EntityFrameworkCore;
using Persona.Models;

namespace Persona.Data;

public class PersonasDbContext : DbContext
{
    public PersonasDbContext(DbContextOptions<PersonasDbContext> options) : base(options)
    {
    }

    public DbSet<Persona.Models.Persona> Personas { get; set; }
} 