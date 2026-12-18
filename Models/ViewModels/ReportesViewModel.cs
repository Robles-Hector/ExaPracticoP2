namespace PrimeVideoApp.Models.ViewModels;

public class ReportesViewModel
{
    public int TotalContenidos { get; set; }
    public List<DistribucionTipoItem> DistribucionPorTipo { get; set; } = new();
    public List<TopAnioItem> TopAnios { get; set; } = new();
}

public class DistribucionTipoItem
{
    public string TipoContenido { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public double Porcentaje { get; set; }
}

public class TopAnioItem
{
    public short AnioLanzamiento { get; set; }
    public int Cantidad { get; set; }
    public int Peliculas { get; set; }
    public int Series { get; set; }
}
