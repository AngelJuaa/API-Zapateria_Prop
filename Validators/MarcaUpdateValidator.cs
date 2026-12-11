using FluentValidation;
using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Validators;

public class MarcaUpdateValidator : AbstractValidator<MarcaUpdateDto>
{
    public MarcaUpdateValidator(IRepository<Proveedor> proveedorRepository)
    {
        RuleFor(x => x.Nombre)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .Length(2, 50).WithMessage("El nombre debe tener entre 2 y 50 caracteres.");

        RuleFor(x => x.ProveedorId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El proveedor es obligatorio.")
            .MustAsync(async (id, _) => await proveedorRepository.GetById(id) is not null)
            .WithMessage("El proveedor que se indicó no existe.");
    }
}
