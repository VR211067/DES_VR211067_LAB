using Ejercicio.Data;
using Ejercicio.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Ejercicio.Controllers;

public class AsignacionController : Controller
{
    private readonly ApplicationDbContext _context;

    public AsignacionController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var asignaciones = _context.Asignaciones
            .Include(a => a.Empleado)
            .Include(a => a.Proyecto);

        return View(await asignaciones.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var asignacion = await _context.Asignaciones
            .Include(a => a.Empleado)
            .Include(a => a.Proyecto)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (asignacion == null) return NotFound();

        return View(asignacion);
    }

    public IActionResult Create()
    {
        CargarListas();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,EmpleadoId,ProyectoId,FechaAsignacion,Rol")] Asignacion asignacion)
    {
        if (ModelState.IsValid)
        {
            _context.Add(asignacion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        CargarListas(asignacion.EmpleadoId, asignacion.ProyectoId);
        return View(asignacion);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var asignacion = await _context.Asignaciones.FindAsync(id);
        if (asignacion == null) return NotFound();

        CargarListas(asignacion.EmpleadoId, asignacion.ProyectoId);
        return View(asignacion);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,EmpleadoId,ProyectoId,FechaAsignacion,Rol")] Asignacion asignacion)
    {
        if (id != asignacion.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(asignacion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AsignacionExists(asignacion.Id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        CargarListas(asignacion.EmpleadoId, asignacion.ProyectoId);
        return View(asignacion);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var asignacion = await _context.Asignaciones
            .Include(a => a.Empleado)
            .Include(a => a.Proyecto)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (asignacion == null) return NotFound();

        return View(asignacion);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var asignacion = await _context.Asignaciones.FindAsync(id);
        if (asignacion != null) _context.Asignaciones.Remove(asignacion);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void CargarListas(int? empleadoId = null, int? proyectoId = null)
    {
        ViewData["EmpleadoId"] = new SelectList(
            _context.Empleados.Select(e => new { e.Id, NombreCompleto = e.Nombre + " " + e.Apellido }),
            "Id",
            "NombreCompleto",
            empleadoId);

        ViewData["ProyectoId"] = new SelectList(_context.Proyectos, "Id", "Nombre", proyectoId);
    }

    private bool AsignacionExists(int id)
    {
        return _context.Asignaciones.Any(e => e.Id == id);
    }
}
