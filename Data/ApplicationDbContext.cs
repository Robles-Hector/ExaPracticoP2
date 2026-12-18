using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Models;

namespace PrimeVideoApp.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Favorito> Favoritos => Set<Favorito>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Favorito>(entity =>
        {
            entity.ToTable("favoritos");
            entity.HasIndex(f => new { f.UsuarioId, f.ContenidoId }).IsUnique();
            entity.HasIndex(f => f.UsuarioId);
            entity.Property(f => f.FechaRegistro)
                  .HasDefaultValueSql("NOW()");
        });
    }
}
