using Ardalis.Result;
using CarLoan.Application.Contract.Pagamentos.Interfaces;
using CarLoan.Application.Query.Pagamentos.Request;
using MediatR;
namespace CarLoan.Application.Query.Pagamentos.Handlers;

public class GetPagamentoByCpfQueryHandler : IRequestHandler<GetPagamentoByCpfQuery, Result<List<PagamentoQueryModel>>>
{
    private readonly IPagamentoReadOnlyRepository _service;
    public GetPagamentoByCpfQueryHandler(IPagamentoReadOnlyRepository service)
    { 
        _service = service;
    }
    public async Task<Result<List<PagamentoQueryModel>>> Handle(GetPagamentoByCpfQuery request, CancellationToken cancellationToken)
    {
        var pagamento = await _service.GetByCpfAsync(request.Cpf);

        return Result.Success(pagamento);
    }
}
