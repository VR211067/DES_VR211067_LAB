using Ejercicio.Models;
using Microsoft.EntityFrameworkCore;

namespace Ejercicio.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (!await context.Empleados.AnyAsync())
        {
            context.Empleados.AddRange(
                new Empleado { Nombre = "Ana", Apellido = "Lopez", FechaContratacion = new DateTime(2022, 1, 10), Puesto = "Desarrolladora" },
                new Empleado { Nombre = "Carlos", Apellido = "Martinez", FechaContratacion = new DateTime(2021, 4, 5), Puesto = "Analista" },
                new Empleado { Nombre = "Sofia", Apellido = "Ramirez", FechaContratacion = new DateTime(2023, 2, 20), Puesto = "Disenadora" },
                new Empleado { Nombre = "Diego", Apellido = "Hernandez", FechaContratacion = new DateTime(2020, 9, 15), Puesto = "Lider Tecnico" },
                new Empleado { Nombre = "Mariana", Apellido = "Castro", FechaContratacion = new DateTime(2024, 3, 1), Puesto = "QA" }
            );

            await context.SaveChangesAsync();
        }

        if (!await context.Proyectos.AnyAsync())
        {
            context.Proyectos.AddRange(
                new Proyecto { Nombre = "Portal Interno", Descripcion = "Sistema web para gestion interna.", FechaInicio = new DateTime(2024, 1, 8) },
                new Proyecto { Nombre = "App Movil", Descripcion = "Aplicacion movil para clientes.", FechaInicio = new DateTime(2024, 2, 12) },
                new Proyecto { Nombre = "Migracion Cloud", Descripcion = "Migracion de servicios a la nube.", FechaInicio = new DateTime(2024, 4, 3) },
                new Proyecto { Nombre = "Mesa de Ayuda", Descripcion = "Plataforma para soporte tecnico.", FechaInicio = new DateTime(2024, 5, 20) },
                new Proyecto { Nombre = "BI Ventas", Descripcion = "Tableros de inteligencia de negocio.", FechaInicio = new DateTime(2024, 6, 10) }
            );

            await context.SaveChangesAsync();
        }

        if (!await context.Asignaciones.AnyAsync())
        {
            var empleados = await context.Empleados.OrderBy(e => e.Id).Take(5).ToListAsync();
            var proyectos = await context.Proyectos.OrderBy(p => p.Id).Take(5).ToListAsync();

            if (empleados.Count >= 5 && proyectos.Count >= 5)
            {
                context.Asignaciones.AddRange(
                    new Asignacion { EmpleadoId = empleados[0].Id, ProyectoId = proyectos[0].Id, FechaAsignacion = new DateTime(2024, 1, 15), Rol = "Desarrollo" },
                    new Asignacion { EmpleadoId = empleados[1].Id, ProyectoId = proyectos[1].Id, FechaAsignacion = new DateTime(2024, 2, 20), Rol = "Analisis" },
                    new Asignacion { EmpleadoId = empleados[2].Id, ProyectoId = proyectos[2].Id, FechaAsignacion = new DateTime(2024, 4, 8), Rol = "UX/UI" },
                    new Asignacion { EmpleadoId = empleados[3].Id, ProyectoId = proyectos[3].Id, FechaAsignacion = new DateTime(2024, 5, 25), Rol = "Coordinacion" },
                    new Asignacion { EmpleadoId = empleados[4].Id, ProyectoId = proyectos[4].Id, FechaAsignacion = new DateTime(2024, 6, 14), Rol = "Pruebas" }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}
