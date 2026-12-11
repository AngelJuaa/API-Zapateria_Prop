using FluentValidation;
using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;

namespace Zapateria.Validators;

public class ZapatoUpdateValidator : AbstractValidator<ZapatoUpdateDto>
{
    public ZapatoUpdateValidator(IRepository<Marca> marcaRepository, IRepository<Categoria> categoriaRepository)
    {
        RuleFor(x => x.Modelo)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El modelo es obligatorio.")
            .Length(2, 60).WithMessage("El modelo debe tener entre 2 y 60 caracteres.");

        RuleFor(x => x.Color)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El color es obligatorio.")
            .Length(3, 30).WithMessage("El color debe tener entre 3 y 30 caracteres.");

        RuleFor(x => x.Precio)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(1m, 100000m).WithMessage("El precio debe estar entre 1 y 100000.");

        RuleFor(x => x.MarcaId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("La marca es obligatoria.")
            .MustAsync(async (id, _) => await marcaRepository.GetById(id) is not null)
            .WithMessage("La marca que se indicó no existe.");

        RuleFor(x => x.CategoriaId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("La categoría es obligatoria.")
            .MustAsync(async (id, _) => await categoriaRepository.GetById(id) is not null)
            .WithMessage("La categoría que se indicó no existe.");
    }
}
