using PracticasPI_Colas_y_Pilas.Consola;
using PracticasPI_Colas_y_Pilas.Estructuras;
using PracticasPI_Colas_y_Pilas.Models;
using PracticasPI_Colas_y_Pilas.Validaciones;

namespace PracticasPI_Colas_y_Pilas.Menus;

//Menu interactivo para gestionar la navegación web con pila
public class MenuNavegador
{
	private NavigadorWeb navegador;
	private UtilidadesConsola consola;

	public MenuNavegador()
	{
		navegador = new NavigadorWeb();
		consola = new UtilidadesConsola();
	}

	//Ejecuta el menú principal del navegador
	public void Ejecutar()
	{
		bool salir = false;

		while (!salir)
		{
			consola.LimpiarPantalla();
			consola.MostrarTitulo("NAVEGADOR WEB CON PILA", ConsoleColor.Cyan);
			consola.MostrarSeparador();

			if (navegador.ObtenerPaginaActual() != null)
			{
				Console.ForegroundColor = ConsoleColor.White;
				Console.WriteLine($"\nPagina actual: {navegador.ObtenerPaginaActual()}");
				Console.ResetColor();
			}
			else
			{
				consola.MostrarDestacado("No hay pagina actual");
			}

			consola.MostrarSeparador();
			consola.MostrarOpcion("1. Navegar a una nueva pagina");
			consola.MostrarOpcion("2. Retroceder a la pagina anterior");
			consola.MostrarOpcion("3. Avanzar a la pagina siguiente");
			consola.MostrarOpcion("4. Ver historial de navegacion");
			consola.MostrarOpcion("5. Salir del navegador");
			consola.MostrarSeparador();

			Console.Write("Elige una opcion: ");
			int opcion = ValidadorEntrada.ObtenerOpcion(1, 5);

			switch (opcion)
			{
				case 1:
					SolicitarNavegacion();
					break;
				case 2:
					RetrocederPagina();
					break;
				case 3:
					AvanzarPagina();
					break;
				case 4:
					VerHistorial();
					break;
				case 5:
					salir = true;
					break;
			}
		}
	}

	//Solicita una URL y navega a la página
	private void SolicitarNavegacion()
	{
		consola.LimpiarPantalla();
		consola.MostrarTitulo("NAVEGAR A UNA PAGINA", ConsoleColor.Cyan);
		string url = ValidadorEntrada.ObtenerURL("Ingresa la URL (ej: https://google.com): ");

		//Validar si la URL ya está siendo visitada
		if (navegador.UrlYaExiste(url))
		{
			consola.MostrarDestacado("La URL ya esta siendo visitada actualmente");
			consola.Pausar();
			return;
		}

		string titulo = ValidadorEntrada.ObtenerTexto("Ingresa el titulo de la pagina: ");

		PaginaWeb pagina = new PaginaWeb(url, titulo);
		navegador.Navegar(pagina);

		consola.MostrarExito($"Navegando a {pagina.Titulo}");
		consola.Pausar();
	}

	//Retrocede a la página anterior
	private void RetrocederPagina()
	{
		consola.LimpiarPantalla();
		consola.MostrarTitulo("RETROCEDER", ConsoleColor.Cyan);

		if (navegador.Retroceder())
		{
			consola.MostrarExito($"Regresando a: {navegador.ObtenerPaginaActual()}");
		}
		else
		{
			consola.MostrarError("No hay paginas anteriores en el historial");
		}

		consola.Pausar();
	}

	//Avanza a la página siguiente
	private void AvanzarPagina()
	{
		consola.LimpiarPantalla();
		consola.MostrarTitulo("AVANZAR", ConsoleColor.Cyan);

		if (navegador.Avanzar())
		{
			consola.MostrarExito($"Avanzando a: {navegador.ObtenerPaginaActual()}");
		}
		else
		{
			consola.MostrarError("No hay paginas siguientes en el historial");
		}

		consola.Pausar();
	}

	//Muestra el historial de navegación completo (incluyendo página actual)
	private void VerHistorial()
	{
		consola.LimpiarPantalla();
		consola.MostrarTitulo("HISTORIAL DE NAVEGACION", ConsoleColor.Cyan);

		List<PaginaWeb> navegacionCompleta = navegador.ObtenerNavegacionCompleta();
		int indiceActual = navegador.ObtenerIndiceActual();

		if (navegacionCompleta.Count == 0)
		{
			consola.MostrarDestacado("El historial esta vacio");
		}
		else
		{
			Console.ForegroundColor = ConsoleColor.White;
			Console.WriteLine($"\nTotal de paginas visitadas: {navegacionCompleta.Count}");
			Console.ResetColor();
			consola.MostrarSeparador();

			//Muestra todas las páginas indicando cuál es la actual
			for (int i = 0; i < navegacionCompleta.Count; i++)
			{
				//Indica cuál es la página actual
				if (i == indiceActual)
				{
					Console.ForegroundColor = ConsoleColor.Green;
					Console.WriteLine($"{i + 1}. {navegacionCompleta[i]} <- ACTUAL");
					Console.ResetColor();
				}
				else
				{
					Console.ForegroundColor = ConsoleColor.White;
					Console.WriteLine($"{i + 1}. {navegacionCompleta[i]}");
					Console.ResetColor();
				}
			}
		}

		consola.MostrarSeparador();
		consola.Pausar();
	}
}
