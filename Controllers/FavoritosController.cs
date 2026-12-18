using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models;
using PrimeVideoApp.Models.ViewModels;

namespace PrimeVideoApp.Controllers;

[Authorize]
public class FavoritosController : Controller
{
    private readonly ApplicationDbContext _identityContext;
    private readonly PrimeVideoContext _primeVideoContext;
    private readonly UserManager<IdentityUser> _userManager;

    public FavoritosController(
        ApplicationDbContext identityContext,
        PrimeVideoContext primeVideoContext,
        UserManager<IdentityUser> userManager)
    {
        _identityContext = identityContext;
        _primeVideoContext = primeVideoContext;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var favoritos = await _identityContext.Favoritos
            .AsNoTracking()
            .Where(f => f.UsuarioId == userId)
            .OrderByDescending(f => f.FechaRegistro)
            .ToListAsync();

        var ids = favoritos.Select(f => f.ContenidoId).ToList();
        var contenidosMap = await _primeVideoContext.Contents
            .AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id);

        var items = favoritos
            .Where(f => contenidosMap.ContainsKey(f.ContenidoId))
            .Select(f =>
            {
                var c = contenidosMap[f.ContenidoId];
                return new FavoritoItemViewModel
                {
                    FavoritoId = f.Id,
                    ContenidoId = f.ContenidoId,
                    Titulo = c.Title,
                    TipoContenido = c.ContentType,
                    AnioLanzamiento = c.ReleaseYear,
                    Clasificacion = c.Rating,
                    FechaRegistro = f.FechaRegistro
                };
            })
            .ToList();

        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int contenidoId, string? returnUrl = null)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var existente = await _identityContext.Favoritos
            .FirstOrDefaultAsync(f => f.UsuarioId == userId && f.ContenidoId == contenidoId);

        if (existente != null)
        {
            _identityContext.Favoritos.Remove(existente);
            TempData["FavoritoMsg"] = "Contenido eliminado de tus favoritos.";
        }
        else
        {
            _identityContext.Favoritos.Add(new Favorito
            {
                UsuarioId = userId,
                ContenidoId = contenidoId,
                FechaRegistro = DateTime.UtcNow
            });
            TempData["FavoritoMsg"] = "Contenido agregado a tus favoritos.";
        }

        await _identityContext.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }
}
