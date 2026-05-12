using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Command.Pagamento.PayPagamento.MakePayment;

public class MakePaymentCommand : IRequest<Result<int>>
{
    public int EmprestimoId { get; set; }
}