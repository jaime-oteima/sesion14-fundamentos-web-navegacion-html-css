namespace MesaDeAyuda;

public class Ticket
{
    public int Id { get; }
    public string Titulo { get; }
    public string Estado { get; }

    public Ticket(int id, string titulo, string estado)
    {
        Id = id;
        Titulo = titulo;
        Estado = estado;
    }
}
