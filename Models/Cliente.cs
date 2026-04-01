namespace PracticasPI_Colas_y_Pilas.Models;

//Representa un cliente esperando en la cola del banco
public class Cliente
{
	public int NumeroTicket { get; set; }
	public string Nombre { get; set; }
	public DateTime HoraLlegada { get; set; }

	public Cliente(int numeroTicket, string nombre)
	{
		NumeroTicket = numeroTicket;
		Nombre = nombre;
		HoraLlegada = DateTime.Now;
	}

	//Retorna una representación en string del cliente
	public override string ToString()
	{
		return $"Ticket #{NumeroTicket} - {Nombre} (Llegada: {HoraLlegada:HH:mm:ss})";
	}
}
