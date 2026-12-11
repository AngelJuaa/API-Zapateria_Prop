using FluentValidation;
using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Validators;

public class InventarioUpdateValidator : AbstractValidator<InventarioUpdateDto>
{
    public InventarioUpdateValidator(IRepository<Zapato> zapatoRepository)
    {
        RuleFor(x => x.ZapatoId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El zapato es obligatorio.")
            .MustAsync(async (id, _) => await zapatoRepository.GetById(id) is not null)
            .WithMessage("El zapato que se indicó no existe.");

        RuleFor(x => x.Talla)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(12m, 33m).WithMessage("La talla (cm) debe estar entre 12 y 33.");

        RuleFor(x => x.Cantidad)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(0, 1000).WithMessage("La cantidad debe estar entre 0 y 1000.");

        RuleFor(x => x.Ubicacion)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("La ubicación es obligatoria.")
            .Length(2, 20).WithMessage("La ubicación debe tener entre 2 y 20 caracteres.");

        RuleFor(x => x.FechaIngreso)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("La fecha de ingreso es obligatoria.")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today)).WithMessage("La fecha de ingreso no puede ser futura.");
    }
}
