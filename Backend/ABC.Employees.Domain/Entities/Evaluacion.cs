using System;
using System.Collections.Generic;

namespace ABC.Employees.Domain.Entities;

public partial class Evaluacion
{
    public int Id { get; set; }

    public int EmpleadoId { get; set; }

    public int EvaluadorId { get; set; }

    public decimal Puntaje { get; set; }

    public string? Comentarios { get; set; }

    public DateOnly FechaEvaluacion { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Empleado Empleado { get; set; } = null!;

    public virtual Empleado Evaluador { get; set; } = null!;
}
