using System.ComponentModel.DataAnnotations;

public class Estudiante
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; }

    public string Identificacion { get; set; }

    public int CarreraId { get; set; }
    public Carrera Carrera { get; set; }
}
