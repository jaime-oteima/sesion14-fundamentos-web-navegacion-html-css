namespace MesaDeAyuda;

public static class TicketsDeEjemplo
{
    public static List<Ticket> Tickets { get; } = new List<Ticket>
    {
        new Ticket(1, "Sin conexión", "Abierto"),
        new Ticket(2, "Error al abrir el sistema", "En curso")
    };

    public static Ticket? BuscarPorId(int id)
    {
        foreach (Ticket ticket in Tickets)
        {
            if (ticket.Id == id)
            {
                return ticket;
            }
        }

        return null;
    }
}
