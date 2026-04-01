using System;
using System.Text.RegularExpressions;

namespace PracticasPI_Colas_y_Pilas.Validaciones;

//Clase centralizada para validar todas las entradas del usuario de forma blindada
public class ValidadorEntrada
{
	//Valida y obtiene una opción numérica del usuario en un rango específico
	public static int ObtenerOpcion(int minimo, int maximo)
	{
		int opcion;
		bool esValido;

		do
		{
			esValido = int.TryParse(Console.ReadLine(), out opcion);

			if (!esValido || opcion < minimo || opcion > maximo)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine($"Debes ingresar un numero entre {minimo} y {maximo}");
				Console.ResetColor();
				esValido = false;
			}
		} while (!esValido);

		return opcion;
	}

	//Valida y obtiene un número entero sin límites de rango
	public static int ObtenerNumeroEntero(string solicitud)
	{
		int numero;
		bool esValido;

		do
		{
			Console.Write(solicitud);
			esValido = int.TryParse(Console.ReadLine(), out numero);

			if (!esValido)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("Debes ingresar un numero entero valido");
				Console.ResetColor();
			}
		} while (!esValido);

		return numero;
	}

	//Valida y obtiene texto sin números ni caracteres especiales
	public static string ObtenerTexto(string solicitud)
	{
		string texto;
		bool esValido;

		do
		{
			Console.Write(solicitud);
			texto = Console.ReadLine() ?? "";

			esValido = !string.IsNullOrWhiteSpace(texto) && Regex.IsMatch(texto, @"^[a-zA-Záéíóúñ\s]+$");

			if (!esValido)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("El texto no puede estar vacio ni contener numeros");
				Console.ResetColor();
			}
		} while (!esValido);

		return texto.Trim();
	}

	//Valida y obtiene una URL válida
	public static string ObtenerURL(string solicitud)
	{
		string url;
		bool esValido;

		do
		{
			Console.Write(solicitud);
			url = Console.ReadLine() ?? "";

			esValido = !string.IsNullOrWhiteSpace(url) && Uri.IsWellFormedUriString(url, UriKind.Absolute);

			if (!esValido)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("Ingresa una URL valida (ej: https://ejemplo.com)");
				Console.ResetColor();
			}
		} while (!esValido);

		return url.Trim();
	}

	//Valida y obtiene un nombre de cliente (texto sin números)
	public static string ObtenerNombreCliente(string solicitud)
	{
		return ObtenerTexto(solicitud);
	}
}
