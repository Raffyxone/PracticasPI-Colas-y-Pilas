using System;

namespace PracticasPI_Colas_y_Pilas.Consola;

//Clase centralizada para gestionar la interfaz visual de la consola con colores y formatos
public class UtilidadesConsola
{
	//Muestra un título con color personalizado y centrado
	public void MostrarTitulo(string titulo, ConsoleColor color = ConsoleColor.Green)
	{
		Console.ForegroundColor = color;
		Console.WriteLine("\n" + titulo);
		Console.WriteLine(new string('═', titulo.Length));
		Console.ResetColor();
	}

	//Muestra un mensaje de error en rojo
	public void MostrarError(string mensaje)
	{
		Console.ForegroundColor = ConsoleColor.Red;
		Console.WriteLine($"\n{mensaje}");
		Console.ResetColor();
	}

	//Muestra un mensaje destacado en amarillo
	public void MostrarDestacado(string mensaje)
	{
		Console.ForegroundColor = ConsoleColor.Yellow;
		Console.WriteLine($"\n{mensaje}");
		Console.ResetColor();
	}

	//Muestra un mensaje de éxito en verde
	public void MostrarExito(string mensaje)
	{
		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine($"\n{mensaje}");
		Console.ResetColor();
	}

	//Muestra un mensaje de información en blanco para destacar del cyan
	public void MostrarInfo(string mensaje)
	{
		Console.ForegroundColor = ConsoleColor.White;
		Console.WriteLine($"\n{mensaje}");
		Console.ResetColor();
	}

	//Limpia la pantalla de consola
	public void LimpiarPantalla()
	{
		Console.Clear();
	}

	//Pausa la ejecución esperando que el usuario presione Enter
	public void Pausar()
	{
		Console.ForegroundColor = ConsoleColor.Gray;
		Console.WriteLine("\nPresiona Enter para continuar");
		Console.ReadLine();
		Console.ResetColor();
	}

	//Muestra un separador visual
	public void MostrarSeparador(ConsoleColor color = ConsoleColor.White)
	{
		Console.ForegroundColor = color;
		Console.WriteLine(new string('─', 60));
		Console.ResetColor();
	}

	//Muestra un menú con opciones en color cyan
	public void MostrarOpcion(string opcion)
	{
		Console.ForegroundColor = ConsoleColor.Cyan;
		Console.WriteLine(opcion);
		Console.ResetColor();
	}
}

