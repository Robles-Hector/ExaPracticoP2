using PrimeVideoApp.Models.PrimeVideo;

namespace PrimeVideoApp.Models.ViewModels;

public class CatalogoViewModel
{
    public List<Content> Contenidos { get; set; } = new();
    public string? BusquedaTitulo { get; set; }
    public string? TipoContenido { get; set; }
    public int PaginaActual { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public HashSet<int> FavoritosIds { get; set; } = new();
}

public class ContenidoDetalleViewModel
{
    public Content Contenido { get; set; } = null!;
    public List<string> Directores { get; set; } = new();
    public List<string> Elenco { get; set; } = new();
    public List<string> Generos { get; set; } = new();
    public List<string> Paises { get; set; } = new();
    public bool EsFavorito { get; set; }
}
