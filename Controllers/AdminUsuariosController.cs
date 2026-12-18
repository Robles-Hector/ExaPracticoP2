using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models.ViewModels;

namespace PrimeVideoApp.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminUsuariosController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminUsuariosController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var model = new List<UsuarioRolViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var logins = await _userManager.GetLoginsAsync(user);
            model.Add(new UsuarioRolViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? user.UserName ?? "(sin correo)",
                EmailConfirmed = user.EmailConfirmed,
                TwoFactorEnabled = user.TwoFactorEnabled,
                RolActual = roles.FirstOrDefault() ?? "Sin rol",
                ExternalProviders = logins.Select(l => l.ProviderDisplayName ?? l.LoginProvider).ToList()
            });
        }

        ViewBag.RolesDisponibles = DbInitializer.Roles;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsignarRol(string userId, string rolSeleccionado)
    {
        if (string.IsNullOrWhiteSpace(userId) || !DbInitializer.Roles.Contains(rolSeleccionado))
        {
            TempData["Error"] = "Datos inválidos para la asignación de rol.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            TempData["Error"] = "Usuario no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        if (!await _roleManager.RoleExistsAsync(rolSeleccionado))
        {
            await _roleManager.CreateAsync(new IdentityRole(rolSeleccionado));
        }

        var rolesActuales = await _userManager.GetRolesAsync(user);
        if (rolesActuales.Any())
        {
            await _userManager.RemoveFromRolesAsync(user, rolesActuales);
        }

        var result = await _userManager.AddToRoleAsync(user, rolSeleccionado);
        if (result.Succeeded)
        {
            TempData["Mensaje"] = $"Rol '{rolSeleccionado}' asignado correctamente a {user.Email}.";
        }
        else
        {
            TempData["Error"] = "No se pudo actualizar el rol del usuario.";
        }

        return RedirectToAction(nameof(Index));
    }
}
