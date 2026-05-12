using FluentValidation;

namespace CarLoan.Application.Command.Emprestimos.CreateEmprestimo;

public class CreateEmprestimoCommandValidator : AbstractValidator<CreateEmprestimoCommand>
{
    public CreateEmprestimoCommandValidator()
    {
        RuleFor(x => x.ClienteId)
            .GreaterThan(0)
            .WithMessage("Cliente é obrigatório");

        RuleFor(x => x.VeiculoId)
            .GreaterThan(0)
            .WithMessage("Veículo é obrigatório");

        RuleFor(x => x.DataInicio)
            .LessThanOrEqualTo(x => x.DataPrevistaDevolucao)
            .WithMessage("Data de início não pode ser maior que a data de devolução");

        RuleFor(x => x.DataPrevistaDevolucao)
            .GreaterThan(x => x.DataInicio)
            .WithMessage("Período inválido");

        RuleFor(x => x.DataInicio)
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("Data de início não pode ser no passado");
    }
}