using Ardalis.Result;
using CarLoan.Application.Contract.Pagamentos.Interfaces;
using CarLoan.Application.Query.Pagamentos.Request;
using MediatR;
namespace CarLoan.Application.Query.Pagamentos.Handlers;

public class GetPagamentoByIdQueryHandler : IRequestHandler<GetPagamentoByIdQuery, Result<PagamentoQueryModel>>
{
    private readonly IPagamentoReadOnlyRepository _service;
    public GetPagamentoByIdQueryHandler(IPagamentoReadOnlyRepository service)
    {
        _service = service;
    }
    public async Task<Result<PagamentoQueryModel>> Handle(GetPagamentoByIdQuery request, CancellationToken cancellationToken)
    {
       var pagamento = await _service.GetByIdAsync(request.PagamentoId);

        return Result.Success(pagamento);
    }
}
