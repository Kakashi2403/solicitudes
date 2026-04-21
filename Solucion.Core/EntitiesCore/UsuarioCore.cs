using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Solucion.Core.EntitiesCore;
public partial class UsuarioCore
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Nombre { get; set; }

    public string Rol { get; set; } = null!;

    public bool Activo { get; set; }


}
