using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Solicitudes.Infrastructure.Persistencia.Entidades;

[Index("PersonajeId", Name = "IX_Solicitudes_PersonajeId")]
public partial class Solicitude
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string? IdExterno { get; set; }

    public int PersonajeId { get; set; }

    [StringLength(150)]
    public string Solicitante { get; set; } = null!;

    [StringLength(150)]
    public string Evento { get; set; } = null!;

    public DateTime FechaEvento { get; set; }

    public int Estado { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    [ForeignKey("PersonajeId")]
    [InverseProperty("Solicitudes")]
    public virtual Personaje Personaje { get; set; } = null!;

}
