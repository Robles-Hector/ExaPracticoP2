using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models.ViewModels;

namespace PrimeVideoApp.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportesController : Controller
{
    private readonly PrimeVideoContext _primeVideoContext;

    public ReportesController(PrimeVideoContext primeVideoContext)
    {
        _primeVideoContext = primeVideoContext;
    }

    public async Task<IActionResult> Index()
    {
        // Reporte A: Distribución del catálogo agrupada por tipo de contenido
        var distribucion = await _primeVideoContext.Contents
            .AsNoTracking()
            .GroupBy(c => c.ContentType)
            .Select(g => new DistribucionTipoItem
            {
                TipoContenido = g.Key,
                Cantidad = g.Count()
            })
            .OrderByDescending(x => x.Cantidad)
            .ToListAsync();

        var totalContenidos = distribucion.Sum(x => x.Cantidad);
        foreach (var item in distribucion)
        {
            item.Porcentaje = totalContenidos > 0
                ? Math.Round(item.Cantidad * 100.0 / totalContenidos, 2)
                : 0;
        }

        // Reporte B: Cinco años con mayor cantidad de contenido (excluyendo registros sin año)
        var topAnios = await _primeVideoContext.Contents
            .AsNoTracking()
            .Where(c => c.ReleaseYear != null)
            .GroupBy(c => c.ReleaseYear!.Value)
            .Select(g => new TopAnioItem
            {
                AnioLanzamiento = g.Key,
                Cantidad = g.Count(),
                Peliculas = g.Count(c => c.ContentType == "MOVIE"),
                Series = g.Count(c => c.ContentType == "TV_SHOW")
            })
            .OrderByDescending(x => x.Cantidad)
            .ThenByDescending(x => x.AnioLanzamiento)
            .Take(5)
            .ToListAsync();

        var viewModel = new ReportesViewModel
        {
            TotalContenidos = totalContenidos,
            DistribucionPorTipo = distribucion,
            TopAnios = topAnios
        };

        return View(viewModel);
    }
}
