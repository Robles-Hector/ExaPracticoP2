using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrimeVideoApp.Models;

[Table("favoritos")]
public class Favorito
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [StringLength(450)]
    [Column("usuario_id")]
    public string UsuarioId { get; set; } = string.Empty;

    [Required]
    [Column("contenido_id")]
    public int ContenidoId { get; set; }

    [Required]
    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}
