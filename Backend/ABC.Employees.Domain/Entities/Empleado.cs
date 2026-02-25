using System;
using System.Collections.Generic;

namespace ABC.Employees.Domain.Entities;

public partial class Empleado
{
    public int Id { get; set; }

    public string Dni { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public DateOnly FechaIngreso { get; set; }

    public decimal Sueldo { get; set; }

    public int DepartamentoId { get; set; }

    public int? Afpid { get; set; }

    public int CargoId { get; set; }

    public bool Estado { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Afp? Afp { get; set; }

    public virtual Cargo Cargo { get; set; } = null!;

    public virtual Departamento Departamento { get; set; } = null!;

    public virtual ICollection<Evaluacion> EvaluacionEmpleado { get; set; } = new List<Evaluacion>();

    public virtual ICollection<Evaluacion> EvaluacionEvaluador { get; set; } = new List<Evaluacion>();

    public virtual ICollection<HistorialLaboral> HistorialLaboral { get; set; } = new List<HistorialLaboral>();

    public virtual Usuario? Usuario { get; set; }
}
