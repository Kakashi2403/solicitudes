using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Solicitudes.Infrastructure.Persistencia.Entidades;

[Index("Email", Name = "IX_Usuarios_Email")]
[Index("Email", Name = "UQ__Usuarios__A9D10534A05939F4", IsUnique = true)]
public partial class Usuario
{
    [Key]
    public int Id { get; set; }

    [StringLength(150)]
    public string Email { get; set; } = null!;

    [StringLength(500)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(150)]
    public string? Nombre { get; set; }

    [StringLength(50)]
    public string Rol { get; set; } = null!;

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaUltimoLogin { get; set; }

    [InverseProperty("Usuario")]
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
