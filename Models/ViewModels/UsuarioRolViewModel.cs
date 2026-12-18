namespace PrimeVideoApp.Models.ViewModels;

public class UsuarioRolViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public string RolActual { get; set; } = string.Empty;
    public List<string> ExternalProviders { get; set; } = new();
}
