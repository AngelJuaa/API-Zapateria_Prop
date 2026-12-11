using FluentValidation;
using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Validators;

public class VentaInsertValidator : AbstractValidator<VentaInsertDto>
{
    public VentaInsertValidator(IRepository<Inventario> inventarioRepository)
    {
        RuleFor(x => x.InventarioId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El inventario es obligatorio.")
            .MustAsync(async (id, _) => await inventarioRepository.GetById(id) is not null)
            .WithMessage("El inventario que se indicó no existe.");

        RuleFor(x => x.Cantidad)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(1, 100).WithMessage("La cantidad debe estar entre 1 y 100.");

        RuleFor(x => x.PrecioUnitario)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(1m, 100000m).WithMessage("El precio unitario debe estar entre 1 y 100000.");

        RuleFor(x => x.FechaVenta)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("La fecha de venta es obligatoria.")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today)).WithMessage("La fecha de venta no puede ser futura.");

        RuleFor(x => x.NombreCliente)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.")
            .Length(2, 50).WithMessage("El nombre del cliente debe tener entre 2 y 50 caracteres.");
    }
}
