using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models;

namespace PrimeVideoApp.Controllers;

public class HomeController : Controller
{
    private readonly PrimeVideoContext _primeVideoContext;

    public HomeController(PrimeVideoContext primeVideoContext)
    {
        _primeVideoContext = primeVideoContext;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalContenidos = await _primeVideoContext.Contents.AsNoTracking().CountAsync();
        ViewBag.TotalPeliculas = await _primeVideoContext.Contents.AsNoTracking().CountAsync(c => c.ContentType == "MOVIE");
        ViewBag.TotalSeries = await _primeVideoContext.Contents.AsNoTracking().CountAsync(c => c.ContentType == "TV_SHOW");
        ViewBag.TotalGeneros = await _primeVideoContext.Genres.AsNoTracking().CountAsync();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
