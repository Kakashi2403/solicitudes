using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Solicitudes.Infrastructure.Persistencia.Entidades;

[Index("ExternalId", Name = "IX_Personajes_ExternalId")]
public partial class Personaje
{
    [Key]
    public int Id { get; set; }

    public int ExternalId { get; set; }

    [StringLength(150)]
    public string Nombre { get; set; } = null!;

    [StringLength(50)]
    public string? Estado { get; set; }

    [StringLength(100)]
    public string? Especie { get; set; }

    [StringLength(50)]
    public string? Genero { get; set; }

    [StringLength(150)]
    public string? Origen { get; set; }

    [StringLength(500)]
    public string? ImagenUrl { get; set; }

    public DateTime FechaImport { get; set; }

    [InverseProperty("Personaje")]
    public virtual ICollection<Solicitude> Solicitudes { get; set; } = new List<Solicitude>();
}
