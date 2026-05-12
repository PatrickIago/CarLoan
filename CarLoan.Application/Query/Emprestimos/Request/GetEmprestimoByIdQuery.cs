using Ardalis.Result;
using MediatR;
namespace CarLoan.Application.Query.Emprestimos.Request;

public class GetEmprestimoByIdQuery : IRequest<Result<EmprestimoQueryModel>>
{
    public GetEmprestimoByIdQuery(int emprestimoId)
    {
        emprestimoId = EmprestimoId;
    }
    public int EmprestimoId { get; set; }
}
