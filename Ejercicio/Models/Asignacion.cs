using System.ComponentModel.DataAnnotations;

namespace Ejercicio.Models;

public class Asignacion
{
    public int Id { get; set; }

    [Required]
    public int EmpleadoId { get; set; }

    public Empleado? Empleado { get; set; }

    [Required]
    public int ProyectoId { get; set; }

    public Proyecto? Proyecto { get; set; }

    [DataType(DataType.Date)]
    public DateTime FechaAsignacion { get; set; }

    [Required]
    [StringLength(100)]
    public string Rol { get; set; } = string.Empty;
}
