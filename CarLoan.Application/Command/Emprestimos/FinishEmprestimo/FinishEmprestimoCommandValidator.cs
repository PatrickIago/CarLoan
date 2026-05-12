using FluentValidation;

namespace CarLoan.Application.Command.Emprestimos.FinishEmprestimo;

public class FinishEmprestimoCommandValidator : AbstractValidator<FinishEmprestimoCommand>
{
    public FinishEmprestimoCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id do empréstimo é obrigatório");
    }
}