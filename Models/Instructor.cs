namespace Herencia.Models;

public class Instructor
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public DateTime FechaContratacion { get; set; }
    public string Correo { get; set; }
    
    // Métodos de Instructor
    public void MostrarDetalles()
    {
        Console.WriteLine($"Instructor: {Nombre} (ID: {Id}) - Contratación: {FechaContratacion}");
    }
}