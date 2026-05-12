using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Query.Pagamentos.Request;
public class GetPagamentoByIdQuery : IRequest<Result<PagamentoQueryModel>>
{
    public GetPagamentoByIdQuery(int pagamentoId)
    {
        pagamentoId = PagamentoId;
    }
    public int PagamentoId { get; set; }
}
