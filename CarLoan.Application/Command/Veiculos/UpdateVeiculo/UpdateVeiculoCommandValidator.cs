using FluentValidation;
using System.Text.RegularExpressions;

namespace CarLoan.Application.Command.Veiculos.UpdateVeiculo;

public class UpdateVeiculoCommandValidator : AbstractValidator<UpdateVeiculoCommand>
{
    public UpdateVeiculoCommandValidator()
    {
        RuleFor(v => v.Id)
            .GreaterThan(0)
            .WithMessage("Id inválido");

        RuleFor(v => v.Marca)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(v => v.Modelo)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(v => v.Placa)
            .NotEmpty()
            .Must(p => !string.IsNullOrEmpty(p) &&
                       Regex.IsMatch(p.ToUpper(), @"^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$"))
            .WithMessage("Placa inválida (padrão Mercosul)");

        RuleFor(v => v.Ano)
            .InclusiveBetween(1980, DateTime.Now.Year + 1);

        RuleFor(v => v.ValorDiaria)
            .GreaterThan(0);

        RuleFor(v => v.ImagemUrl)
            .NotEmpty();

        RuleFor(v => v.Status)
            .IsInEnum();
    }
}