using System.ComponentModel.DataAnnotations;

namespace PC2.Models;

public class Curso
{
    public int Id { get; set; }
    [Required, StringLength(10)] public string Codigo { get; set; }
    [Required] public string Nombre { get; set; }
    [Range(1, int.MaxValue)] public int Creditos { get; set; }
    public int CupoMaximo { get; set; }
    public DateTime HorarioInicio { get; set; }
    public DateTime HorarioFin { get; set; }
    public bool Activo { get; set; }
}