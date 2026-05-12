using Ardalis.Result;
using MediatR;
using CarLoan.Application.Contract.Pagamentos.Interfaces;

namespace CarLoan.Application.Command.Pagamento.PayPagamento.MakePayment;

public class MakePaymentCommandHandler
    : IRequestHandler<MakePaymentCommand, Result<int>>
{
    private readonly IPagamentoWriteOnlyRepository _repository;

    public MakePaymentCommandHandler(IPagamentoWriteOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<int>> Handle(MakePaymentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var pagamentoId = await _repository.MakePaymentAsync(request.EmprestimoId);

            return Result.Success(pagamentoId);
        }
        catch (Exception ex)
        {
            return Result.Error(ex.Message);
        }
    }
}