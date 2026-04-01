using PracticasPI_Colas_y_Pilas.Consola;
using PracticasPI_Colas_y_Pilas.Validaciones;

namespace PracticasPI_Colas_y_Pilas.Menus;

//Menu principal que coordina la navegación entre los diferentes ejercicios
public class MenuPrincipal
{
	private UtilidadesConsola consola;
	private MenuNavegador menuNavegador;
	private MenuBanco menuBanco;

	public MenuPrincipal()
	{
		consola = new UtilidadesConsola();
		menuNavegador = new MenuNavegador();
		menuBanco = new MenuBanco();
	}

	//Ejecuta el menú principal
	public void Ejecutar()
	{
		bool salir = false;

		while (!salir)
		{
			consola.LimpiarPantalla();
			consola.MostrarTitulo("*** PILAS Y COLAS - ESTRUCTURAS DE DATOS ***", ConsoleColor.Green);
			consola.MostrarSeparador();

			consola.MostrarOpcion("1. Navegador Web (Pila)");
			consola.MostrarOpcion("2. Sistema Bancario (Cola)");
			consola.MostrarOpcion("3. Salir");
			consola.MostrarSeparador();

			Console.Write("Elige una opcion: ");
			int opcion = ValidadorEntrada.ObtenerOpcion(1, 3);

			switch (opcion)
			{
				case 1:
					menuNavegador.Ejecutar();
					break;
				case 2:
					menuBanco.Ejecutar();
					break;
				case 3:
					salir = true;
					consola.LimpiarPantalla();
					consola.MostrarExito("Gracias por usar la aplicacion. Hasta luego!");
					break;
			}
		}
	}
}
