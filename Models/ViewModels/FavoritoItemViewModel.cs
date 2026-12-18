namespace PrimeVideoApp.Models.ViewModels;

public class FavoritoItemViewModel
{
    public int FavoritoId { get; set; }
    public int ContenidoId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string TipoContenido { get; set; } = string.Empty;
    public short? AnioLanzamiento { get; set; }
    public string? Clasificacion { get; set; }
    public DateTime FechaRegistro { get; set; }
}
