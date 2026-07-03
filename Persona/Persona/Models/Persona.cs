using System.ComponentModel.DataAnnotations;

namespace Persona.Models;

public class Persona
{
    public int Id { get; set; }

    [Required]
    public string DUI { get; set; }

    [Required]
    public string Nombre { get; set; } b  

    [Required]
    public string Apellido { get; set; }

    [DataType(DataType.Date)]
    public DateTime FechaNacimiento { get; set; }

    [Required]
    public string Direccion { get; set; }

    [Required]
    [EmailAddress]
    public string CorreoElectronico { get; set; }
}