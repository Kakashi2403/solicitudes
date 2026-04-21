using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Solucion.Core.EntitiesCore;

public partial class SolicitudeCore
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [StringLength(150)]
    public string Title { get; set; } = null!;

    [StringLength(150)]
    public string Description { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public virtual PersonajeCore PersonajeCore { get; set; } = null!;
}
