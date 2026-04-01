namespace PracticasPI_Colas_y_Pilas.Models;

//Representa una página web con URL y título
public class PaginaWeb
{
	public string URL { get; set; }
	public string Titulo { get; set; }

	public PaginaWeb(string url, string titulo)
	{
		URL = url;
		Titulo = titulo;
	}

	//Retorna una representación en string de la página
	public override string ToString()
	{
		return $"{Titulo} ({URL})";
	}
}
