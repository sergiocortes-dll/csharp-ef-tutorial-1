namespace Herencia.Models;

public class Estudiante
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public DateTime FechaInscripcion { get; set; }
    public string Correo { get; set; }
    
    // Métodos de estudiante
    public void MostrarDetalles()
    {
        Console.WriteLine($"Estudiante: {Nombre} (ID: {Id}) - Inscrito el: {FechaInscripcion}");
    }
}