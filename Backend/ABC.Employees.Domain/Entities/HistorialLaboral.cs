using System;
using System.Collections.Generic;

namespace ABC.Employees.Domain.Entities;

public partial class HistorialLaboral
{
    public int Id { get; set; }

    public int EmpleadoId { get; set; }

    public int CargoId { get; set; }

    public int DepartamentoId { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public virtual Cargo Cargo { get; set; } = null!;

    public virtual Departamento Departamento { get; set; } = null!;

    public virtual Empleado Empleado { get; set; } = null!;
}
