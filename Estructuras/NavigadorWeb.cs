using PracticasPI_Colas_y_Pilas.Models;

namespace PracticasPI_Colas_y_Pilas.Estructuras;

//Gestiona el historial de navegación usando una estructura similar a la de navegadores reales
public class NavigadorWeb
{
	private List<PaginaWeb> historial;
	private int indiceActual;

	public NavigadorWeb()
	{
		historial = new List<PaginaWeb>();
		indiceActual = -1;
	}

	//Valida si una URL ya está siendo visitada actualmente
	public bool UrlYaExiste(string url)
	{
		return indiceActual >= 0 && indiceActual < historial.Count &&
		       historial[indiceActual].URL.Equals(url, StringComparison.OrdinalIgnoreCase);
	}

	//Navega a una nueva página y guarda en el historial
	public void Navegar(PaginaWeb pagina)
	{
		//Si hay un retroceso previo, elimina las páginas "adelantadas" al navegar a una nueva
		if (indiceActual >= 0 && indiceActual < historial.Count - 1)
		{
			historial.RemoveRange(indiceActual + 1, historial.Count - indiceActual - 1);
		}

		historial.Add(pagina);
		indiceActual = historial.Count - 1;
	}

	//Retroscede a la página anterior sin eliminarla del historial
	public bool Retroceder()
	{
		if (indiceActual <= 0)
		{
			return false;
		}

		indiceActual--;
		return true;
	}

	//Avanza a la página siguiente (si es que se retrocedió antes)
	public bool Avanzar()
	{
		if (indiceActual >= historial.Count - 1)
		{
			return false;
		}

		indiceActual++;
		return true;
	}

	//Retorna la página actual
	public PaginaWeb? ObtenerPaginaActual()
	{
		if (indiceActual >= 0 && indiceActual < historial.Count)
		{
			return historial[indiceActual];
		}
		return null;
	}

	//Retorna el historial completo con color visual en la posición actual
	public List<PaginaWeb> ObtenerNavegacionCompleta()
	{
		return new List<PaginaWeb>(historial);
	}

	//Retorna el índice de la página actual
	public int ObtenerIndiceActual()
	{
		return indiceActual;
	}

	//Retorna la cantidad de páginas en el historial
	public int ContarHistorial()
	{
		return historial.Count;
	}

	//Limpia el historial completo
	public void LimpiarHistorial()
	{
		historial.Clear();
		indiceActual = -1;
	}
}

