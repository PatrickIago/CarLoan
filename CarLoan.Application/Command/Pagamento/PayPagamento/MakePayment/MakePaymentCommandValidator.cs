using FluentValidation;

namespace CarLoan.Application.Command.Pagamento.PayPagamento.MakePayment;

public class MakePaymentCommandValidator : AbstractValidator<MakePaymentCommand>
{
    public MakePaymentCommandValidator()
    {
        RuleFor(x => x.EmprestimoId)
            .GreaterThan(0)
            .WithMessage("Id do empréstimo inválido");
    }
}