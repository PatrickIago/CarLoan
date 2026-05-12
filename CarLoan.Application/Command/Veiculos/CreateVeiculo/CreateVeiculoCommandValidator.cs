using FluentValidation;
using System.Text.RegularExpressions;

namespace CarLoan.Application.Command.Veiculos.CreateVeiculo;

public class CreateVeiculoCommandValidator : AbstractValidator<CreateVeiculoCommand>
{
    public CreateVeiculoCommandValidator()
    {
        RuleFor(v => v.Marca)
            .NotEmpty()
            .WithMessage("A marca deve ser informada")
            .MaximumLength(50);

        RuleFor(v => v.Modelo)
            .NotEmpty()
            .WithMessage("O modelo deve ser informado")
            .MaximumLength(100);

        RuleFor(v => v.Placa)
            .NotEmpty()
            .WithMessage("A placa deve ser informada")
            .Length(7, 8)
            .WithMessage("A placa deve ter entre 7 e 8 caracteres")
            .Must(p => Regex.IsMatch(p.ToUpper(), @"^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$"))
            .WithMessage("Placa inválida (padrão Mercosul)");

        RuleFor(v => v.Ano)
            .InclusiveBetween(1980, DateTime.Now.Year + 1)
            .WithMessage("Ano inválido");

        RuleFor(v => v.ValorDiaria)
            .GreaterThan(0)
            .WithMessage("O valor da diária deve ser maior que zero");

        RuleFor(v => v.ImagemUrl)
            .NotEmpty()
            .WithMessage("A imagem deve ser informada");

        RuleFor(v => v.Status)
            .IsInEnum()
            .WithMessage("Status inválido");
    }
}