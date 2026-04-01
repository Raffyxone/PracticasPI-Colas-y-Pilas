using PracticasPI_Colas_y_Pilas.Consola;
using PracticasPI_Colas_y_Pilas.Estructuras;
using PracticasPI_Colas_y_Pilas.Models;
using PracticasPI_Colas_y_Pilas.Validaciones;

namespace PracticasPI_Colas_y_Pilas.Menus;

//Menu interactivo para gestionar la cola de clientes del banco
public class MenuBanco
{
	private ColaBanco cola;
	private UtilidadesConsola consola;

	public MenuBanco()
	{
		cola = new ColaBanco();
		consola = new UtilidadesConsola();
	}

	//Ejecuta el menú principal del banco
	public void Ejecutar()
	{
		bool salir = false;

		while (!salir)
		{
			consola.LimpiarPantalla();
			consola.MostrarTitulo("SISTEMA DE ATENCION BANCARIA", ConsoleColor.Magenta);
			consola.MostrarSeparador();

			int clientesEnEspera = cola.ContarClientesEnEspera();
			Console.ForegroundColor = ConsoleColor.White;
			Console.WriteLine($"\nClientes en espera: {clientesEnEspera}");
			Console.ResetColor();

			Cliente? proximoCliente = cola.ObtenerProximoCliente();
			if (proximoCliente != null)
			{
				Console.ForegroundColor = ConsoleColor.White;
				Console.WriteLine($"Proximo a atender: {proximoCliente}");
				Console.ResetColor();
			}
			else
			{
				consola.MostrarDestacado("No hay clientes en espera");
			}

			consola.MostrarSeparador();
			consola.MostrarOpcion("1. Registrar nuevo cliente");
			consola.MostrarOpcion("2. Atender al proximo cliente");
			consola.MostrarOpcion("3. Ver cola de espera");
			consola.MostrarOpcion("4. Salir del sistema");
			consola.MostrarSeparador();

			Console.Write("Elige una opcion: ");
			int opcion = ValidadorEntrada.ObtenerOpcion(1, 4);

			switch (opcion)
			{
				case 1:
					RegistrarCliente();
					break;
				case 2:
					AtenderCliente();
					break;
				case 3:
					VerCola();
					break;
				case 4:
					salir = true;
					break;
			}
		}
	}

	//Registra un nuevo cliente en la cola
	private void RegistrarCliente()
	{
		consola.LimpiarPantalla();
		consola.MostrarTitulo("REGISTRAR NUEVO CLIENTE", ConsoleColor.Magenta);

		string nombre = ValidadorEntrada.ObtenerNombreCliente("Ingresa el nombre del cliente: ");
		int numeroTicket = cola.AgregarCliente(nombre);

		consola.MostrarExito($"Cliente registrado con ticket #{numeroTicket}");
		consola.Pausar();
	}

	//Atiende al próximo cliente de la cola
	private void AtenderCliente()
	{
		consola.LimpiarPantalla();
		consola.MostrarTitulo("ATENDER CLIENTE", ConsoleColor.Magenta);

		Cliente? clienteAtendido = cola.AtenderCliente();

		if (clienteAtendido != null)
		{
			consola.MostrarExito($"Atendiendo a: {clienteAtendido}");
			//Simula tiempo de atención
			System.Threading.Thread.Sleep(1500);
			consola.MostrarExito($"Cliente {clienteAtendido.Nombre} ha sido atendido exitosamente");
		}
		else
		{
			consola.MostrarError("No hay clientes para atender");
		}

		consola.Pausar();
	}

	//Muestra todos los clientes en la cola
	private void VerCola()
	{
		consola.LimpiarPantalla();
		consola.MostrarTitulo("COLA DE ESPERA", ConsoleColor.Magenta);

		List<Cliente> clientesEnEspera = cola.ObtenerClientesEnEspera();

		if (clientesEnEspera.Count == 0)
		{
			consola.MostrarDestacado("No hay clientes en la cola");
		}
		else
		{
			Console.ForegroundColor = ConsoleColor.White;
			Console.WriteLine($"\nTotal de clientes en espera: {clientesEnEspera.Count}");
			Console.ResetColor();
			consola.MostrarSeparador();

			//Itera la cola en orden FIFO (First In First Out)
			for (int i = 0; i < clientesEnEspera.Count; i++)
			{
				Console.ForegroundColor = ConsoleColor.White;
				Console.WriteLine($"Posicion {i + 1}. {clientesEnEspera[i]}");
				Console.ResetColor();
			}
		}

		consola.MostrarSeparador();
		consola.Pausar();
	}
}
