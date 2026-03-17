using System.ComponentModel.DataAnnotations;

public class Carrera
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; }

    public string Descripcion { get; set; }
}