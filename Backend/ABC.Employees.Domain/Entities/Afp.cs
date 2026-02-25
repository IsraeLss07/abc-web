using System;
using System.Collections.Generic;

namespace ABC.Employees.Domain.Entities;

public partial class Afp
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal PorcentajeAporte { get; set; }

    public bool Estado { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Empleado> Empleado { get; set; } = new List<Empleado>();
}
