using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Solicitudes.Infrastructure.Persistencia.Entidades;

public partial class RefreshToken
{
    [Key]
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    [StringLength(500)]
    public string Token { get; set; } = null!;

    public DateTime FechaExpiracion { get; set; }

    public bool Revocado { get; set; }

    public DateTime FechaCreacion { get; set; }

    [ForeignKey("UsuarioId")]
    [InverseProperty("RefreshTokens")]
    public virtual Usuario Usuario { get; set; } = null!;
}
