using FluentValidation;
using Zapateria.DTOs;

namespace Zapateria.Validators;

public class CategoriaInsertValidator : AbstractValidator<CategoriaInsertDto>
{
    public CategoriaInsertValidator()
    {
        RuleFor(x => x.Nombre)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .Length(2, 30).WithMessage("El nombre debe tener entre 2 y 30 caracteres.");

        RuleFor(x => x.Descripcion)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("La descripción es obligatoria.")
            .Length(5, 150).WithMessage("La descripción debe tener entre 5 y 150 caracteres.");
    }
}
