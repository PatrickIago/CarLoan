using Ardalis.Result;
using CarLoan.Application.Contract.Clientes.Interfaces;
using CarLoan.Application.Contract.Emprestimos.Interfaces;
using CarLoan.Application.Query.Emprestimos.Request;
using MediatR;

namespace CarLoan.Application.Query.Emprestimos.Handlers;
public class GetEmprestimoQueryHandler : IRequestHandler<GetEmprestimoQuery, Result<List<EmprestimoQueryModel>>>
{
    private readonly IEmprestimoReadOnlyRepository _service;

    public GetEmprestimoQueryHandler(IEmprestimoReadOnlyRepository service)
    {
        _service = service;
    }

    public async Task<Result<List<EmprestimoQueryModel>>> Handle(GetEmprestimoQuery request, CancellationToken cancellationToken)
    {
        var emprestimos = await _service.GetEmprestimosAsync();
        return Result.Success(emprestimos);
    }
}
