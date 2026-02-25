using System;
using System.Collections.Generic;

namespace ABC.Employees.Domain.Entities;

public partial class Cargo
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int NivelJerarquico { get; set; }

    public bool Estado { get; set; }

    public virtual ICollection<Empleado> Empleado { get; set; } = new List<Empleado>();

    public virtual ICollection<HistorialLaboral> HistorialLaboral { get; set; } = new List<HistorialLaboral>();
}
