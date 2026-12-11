using FluentValidation;
using Zapateria.DTOs;

namespace Zapateria.Validators;

public class ProveedorUpdateValidator : AbstractValidator<ProveedorUpdateDto>
{
    public ProveedorUpdateValidator()
    {
        RuleFor(x => x.Nombre)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .Length(2, 50).WithMessage("El nombre debe tener entre 2 y 50 caracteres.");

        RuleFor(x => x.Pais)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El país es obligatorio.")
            .Length(2, 50).WithMessage("El país debe tener entre 2 y 50 caracteres.");

        RuleFor(x => x.Telefono)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .Matches(@"^\+?\d{7,14}$").WithMessage("El teléfono debe tener de 7 a 14 dígitos y puede iniciar con +.");
    }
}
