using System.ComponentModel.DataAnnotations;

namespace Ejercicio.Models;

public class Empleado
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellido { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime FechaContratacion { get; set; }

    [Required]
    [StringLength(100)]
    public string Puesto { get; set; } = string.Empty;

    public ICollection<Asignacion> Asignaciones { get; set; } = new List<Asignacion>();
}
