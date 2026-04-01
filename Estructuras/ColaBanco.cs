using PracticasPI_Colas_y_Pilas.Models;

namespace PracticasPI_Colas_y_Pilas.Estructuras;

//Gestiona la cola de clientes en el banco
public class ColaBanco
{
	private Queue<Cliente> cola;
	private int proximoTicket;

	public ColaBanco()
	{
		cola = new Queue<Cliente>();
		proximoTicket = 1;
	}

	//Añade un nuevo cliente a la cola con un número de ticket
	public int AgregarCliente(string nombre)
	{
		Cliente cliente = new Cliente(proximoTicket, nombre);
		cola.Enqueue(cliente);
		proximoTicket++;
		return cliente.NumeroTicket;
	}

	//Atiende al próximo cliente en la cola (retorna null si no hay clientes)
	public Cliente? AtenderCliente()
	{
		if (cola.Count == 0)
		{
			return null;
		}
		return cola.Dequeue();
	}

	//Retorna el cliente que está siendo atendido (próximo en la cola) sin sacarlo de la cola
	public Cliente? ObtenerProximoCliente()
	{
		if (cola.Count == 0)
		{
			return null;
		}
		return cola.Peek();
	}

	//Retorna todos los clientes en espera
	public List<Cliente> ObtenerClientesEnEspera()
	{
		return cola.ToList();
	}

	//Retorna la cantidad de clientes en la cola
	public int ContarClientesEnEspera()
	{
		return cola.Count;
	}

	//Limpia la cola completamente
	public void LimpiarCola()
	{
		cola.Clear();
		proximoTicket = 1;
	}
}

