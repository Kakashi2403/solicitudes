using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Solucion.Core.EntitiesCore;

public partial class SolicitudeCore
{
    [Key]
    public int Id { get; set; }

    public string? IdExterno { get; set; }

    public int PersonajeId { get; set; }

    public string Solicitante { get; set; } = null!;

    public string Evento { get; set; } = null!;

    public DateTime FechaEvento { get; set; }

    public int Estado { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }
    public virtual PersonajeCore PersonajeCore { get; set; } = null!;
}
