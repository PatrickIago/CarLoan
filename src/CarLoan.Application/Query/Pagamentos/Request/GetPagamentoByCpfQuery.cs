using Ardalis.Result;
using MediatR;
namespace CarLoan.Application.Query.Pagamentos.Request;
public class GetPagamentoByCpfQuery : IRequest<Result<List<PagamentoQueryModel>>>
{
	public GetPagamentoByCpfQuery(string cpf)
	{
		Cpf = cpf;
	}
    public string Cpf { get; set; }

}
