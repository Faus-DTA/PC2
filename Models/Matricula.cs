namespace PC2.Models;

public enum EstadoMatricula { Pendiente, Confirmada, Cancelada }

public class Matricula
{
    public int Id { get; set; }
    public int CursoId { get; set; }
    public string UsuarioId { get; set; }
    public DateTime FechaRegistro { get; set; }
    public EstadoMatricula Estado { get; set; }
}