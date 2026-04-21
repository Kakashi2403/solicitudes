using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Solucion.Core.EntitiesCore;
public partial class PersonajeCore
{
    public int Id { get; set; }

    public int ExternalId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Estado { get; set; }

    public string? Especie { get; set; }

    public string? Genero { get; set; }

    public string? Origen { get; set; }

    public string? ImagenUrl { get; set; }

    public DateTime FechaImport { get; set; }

}
