using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models.ViewModels;

namespace PrimeVideoApp.Controllers;

[Authorize]
public class CatalogoController : Controller
{
    private readonly PrimeVideoContext _primeVideoContext;
    private readonly ApplicationDbContext _identityContext;
    private readonly UserManager<IdentityUser> _userManager;
    private const int TamanoPagina = 20;

    public CatalogoController(
        PrimeVideoContext primeVideoContext,
        ApplicationDbContext identityContext,
        UserManager<IdentityUser> userManager)
    {
        _primeVideoContext = primeVideoContext;
        _identityContext = identityContext;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? busquedaTitulo, string? tipoContenido, int pagina = 1)
    {
        if (pagina < 1) pagina = 1;

        var query = _primeVideoContext.Contents.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(busquedaTitulo))
        {
            var termino = $"%{busquedaTitulo.Trim()}%";
            query = query.Where(c => EF.Functions.ILike(c.Title, termino));
        }

        if (!string.IsNullOrWhiteSpace(tipoContenido))
        {
            query = query.Where(c => c.ContentType == tipoContenido);
        }

        var totalRegistros = await query.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)TamanoPagina));
        if (pagina > totalPaginas) pagina = totalPaginas;

        var contenidos = await query
            .OrderByDescending(c => c.ReleaseYear)
            .ThenBy(c => c.Title)
            .Skip((pagina - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .ToListAsync();

        var userId = _userManager.GetUserId(User);
        var favoritosIds = string.IsNullOrEmpty(userId)
            ? new HashSet<int>()
            : (await _identityContext.Favoritos
                .AsNoTracking()
                .Where(f => f.UsuarioId == userId)
                .Select(f => f.ContenidoId)
                .ToListAsync()).ToHashSet();

        var viewModel = new CatalogoViewModel
        {
            Contenidos = contenidos,
            BusquedaTitulo = busquedaTitulo,
            TipoContenido = tipoContenido,
            PaginaActual = pagina,
            TotalPaginas = totalPaginas,
            TotalRegistros = totalRegistros,
            FavoritosIds = favoritosIds
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var contenido = await _primeVideoContext.Contents
            .AsNoTracking()
            .Include(c => c.Genres)
            .Include(c => c.Countries)
            .Include(c => c.ContentPeople)
                .ThenInclude(cp => cp.Person)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contenido == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        var esFavorito = !string.IsNullOrEmpty(userId) && await _identityContext.Favoritos
            .AsNoTracking()
            .AnyAsync(f => f.UsuarioId == userId && f.ContenidoId == id);

        var viewModel = new ContenidoDetalleViewModel
        {
            Contenido = contenido,
            Directores = contenido.ContentPeople
                .Where(cp => cp.Role == "DIRECTOR")
                .OrderBy(cp => cp.CreditOrder)
                .Select(cp => cp.Person.Name)
                .ToList(),
            Elenco = contenido.ContentPeople
                .Where(cp => cp.Role == "CAST")
                .OrderBy(cp => cp.CreditOrder)
                .Select(cp => cp.Person.Name)
                .ToList(),
            Generos = contenido.Genres.Select(g => g.Name).OrderBy(n => n).ToList(),
            Paises = contenido.Countries.Select(p => p.Name).OrderBy(n => n).ToList(),
            EsFavorito = esFavorito
        };

        return View(viewModel);
    }
}
