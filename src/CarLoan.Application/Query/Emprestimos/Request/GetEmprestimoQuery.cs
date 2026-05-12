using Ardalis.Result;
using MediatR;
namespace CarLoan.Application.Query.Emprestimos.Request;
public class GetEmprestimoQuery : IRequest<Result<List<EmprestimoQueryModel>>>
{
    public GetEmprestimoQuery()
    {
    }
}
