using ABC.Employees.Application.DTOs.Empleado;
using FluentValidation;

namespace ABC.Employees.Application.Validators.Empleado;

public class CreateEmpleadoRequestValidator : AbstractValidator<CreateEmpleadoRequest>
{
    public CreateEmpleadoRequestValidator()
    {
        RuleFor(x => x.Dni)
            .NotEmpty().WithMessage("El DNI es requerido")
            .Length(8).WithMessage("El DNI debe tener 8 caracteres")
            .Matches(@"^\d{8}$").WithMessage("El DNI debe tener 8 dígitos");

        RuleFor(x => x.Nombres)
            .NotEmpty().WithMessage("Los nombres son requeridos")
            .Length(1, 100).WithMessage("Los nombres no pueden exceder 100 caracteres");

        RuleFor(x => x.Apellidos)
            .NotEmpty().WithMessage("Los apellidos son requeridos")
            .Length(1, 100).WithMessage("Los apellidos no pueden exceder 100 caracteres");

        RuleFor(x => x.FechaNacimiento)
            .NotEmpty().WithMessage("La fecha de nacimiento es requerida")
            .Must(BeInThePast).WithMessage("La fecha de nacimiento debe ser anterior a hoy")
            .Must(BeAtLeast18YearsOld).WithMessage("El empleado debe tener al menos 18 años");

        RuleFor(x => x.FechaIngreso)
            .NotEmpty().WithMessage("La fecha de ingreso es requerida")
            .Must(BeInThePastOrToday).WithMessage("La fecha de ingreso no puede ser futura");

        RuleFor(x => x.Sueldo)
            .GreaterThan(0).WithMessage("El sueldo debe ser mayor a 0")
            .LessThanOrEqualTo(999999.99m).WithMessage("El sueldo no puede exceder 999999.99");

        RuleFor(x => x.NombreDepartamento)
            .NotEmpty().WithMessage("El nombre del departamento es requerido")
            .Length(1, 100).WithMessage("El nombre del departamento no puede exceder 100 caracteres");

        RuleFor(x => x.NombreCargo)
            .NotEmpty().WithMessage("El nombre del cargo es requerido")
            .Length(1, 100).WithMessage("El nombre del cargo no puede exceder 100 caracteres");

        RuleFor(x => x.NombreAFP)
            .NotEmpty().WithMessage("El nombre de la AFP es requerido")
            .Length(1, 100).WithMessage("El nombre de la AFP no puede exceder 100 caracteres");
    }

    private bool BeInThePast(DateOnly date)
    {
        return date < DateOnly.FromDateTime(DateTime.Now);
    }

    private bool BeInThePastOrToday(DateOnly date)
    {
        return date <= DateOnly.FromDateTime(DateTime.Now);
    }

    private bool BeAtLeast18YearsOld(DateOnly fechaNacimiento)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var age = today.Year - fechaNacimiento.Year;
        if (today.Month < fechaNacimiento.Month || 
            (today.Month == fechaNacimiento.Month && today.Day < fechaNacimiento.Day))
        {
            age--;
        }
        return age >= 18;
    }
}
