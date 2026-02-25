using System;
using System.Collections.Generic;

namespace ABC.Employees.Domain.Entities;

public partial class Usuario
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Correo { get; set; }

    public int? EmpleadoId { get; set; }

    public int RolId { get; set; }

    public bool Estado { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Empleado? Empleado { get; set; }

    public virtual Rol Rol { get; set; } = null!;
}
