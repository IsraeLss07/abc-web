using ABC.Employees.Application.DTOs.Empleado;
using FluentValidation;

namespace ABC.Employees.Application.Validators.Empleado;

public class UpdateEmpleadoRequestValidator : AbstractValidator<UpdateEmpleadoRequest>
{
    public UpdateEmpleadoRequestValidator()
    {
        // DNI - solo validar si se proporciona
        When(x => !string.IsNullOrEmpty(x.Dni), () =>
        {
            RuleFor(x => x.Dni)
                .Length(8).WithMessage("El DNI debe tener 8 caracteres")
                .Matches(@"^\d{8}$").WithMessage("El DNI debe tener 8 dígitos");
        });

        // Nombres - solo validar si se proporciona
        When(x => !string.IsNullOrEmpty(x.Nombres), () =>
        {
            RuleFor(x => x.Nombres)
                .Length(1, 100).WithMessage("Los nombres no pueden exceder 100 caracteres");
        });

        // Apellidos - solo validar si se proporciona
        When(x => !string.IsNullOrEmpty(x.Apellidos), () =>
        {
            RuleFor(x => x.Apellidos)
                .Length(1, 100).WithMessage("Los apellidos no pueden exceder 100 caracteres");
        });

        // FechaNacimiento - solo validar si se proporciona
        When(x => x.FechaNacimiento.HasValue, () =>
        {
            RuleFor(x => x.FechaNacimiento)
                .Must(BeInThePast).WithMessage("La fecha de nacimiento debe ser anterior a hoy")
                .Must(BeAtLeast18YearsOld).WithMessage("El empleado debe tener al menos 18 años");
        });

        // FechaIngreso - solo validar si se proporciona
        When(x => x.FechaIngreso.HasValue, () =>
        {
            RuleFor(x => x.FechaIngreso)
                .Must(BeInThePastOrToday).WithMessage("La fecha de ingreso no puede ser futura");
        });

        // Sueldo - solo validar si se proporciona
        When(x => x.Sueldo.HasValue, () =>
        {
            RuleFor(x => x.Sueldo)
                .GreaterThan(0).WithMessage("El sueldo debe ser mayor a 0")
                .LessThanOrEqualTo(999999.99m).WithMessage("El sueldo no puede exceder 999999.99");
        });

        // NombreDepartamento - solo validar si se proporciona
        When(x => !string.IsNullOrEmpty(x.NombreDepartamento), () =>
        {
            RuleFor(x => x.NombreDepartamento)
                .Length(1, 100).WithMessage("El nombre del departamento no puede exceder 100 caracteres");
        });

        // NombreCargo - solo validar si se proporciona
        When(x => !string.IsNullOrEmpty(x.NombreCargo), () =>
        {
            RuleFor(x => x.NombreCargo)
                .Length(1, 100).WithMessage("El nombre del cargo no puede exceder 100 caracteres");
        });

        // NombreAFP - solo validar si se proporciona
        When(x => !string.IsNullOrEmpty(x.NombreAFP), () =>
        {
            RuleFor(x => x.NombreAFP)
                .Length(1, 100).WithMessage("El nombre de la AFP no puede exceder 100 caracteres");
        });
    }

    private bool BeInThePast(DateOnly? date)
    {
        if (!date.HasValue) return true;
        return date.Value < DateOnly.FromDateTime(DateTime.Now);
    }

    private bool BeInThePastOrToday(DateOnly? date)
    {
        if (!date.HasValue) return true;
        return date.Value <= DateOnly.FromDateTime(DateTime.Now);
    }

    private bool BeAtLeast18YearsOld(DateOnly? fechaNacimiento)
    {
        if (!fechaNacimiento.HasValue) return true;
        
        var today = DateOnly.FromDateTime(DateTime.Now);
        var age = today.Year - fechaNacimiento.Value.Year;
        if (today.Month < fechaNacimiento.Value.Month || 
            (today.Month == fechaNacimiento.Value.Month && today.Day < fechaNacimiento.Value.Day))
        {
            age--;
        }
        return age >= 18;
    }
}
