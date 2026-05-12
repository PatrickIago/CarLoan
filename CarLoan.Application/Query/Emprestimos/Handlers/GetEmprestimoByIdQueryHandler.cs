using Ardalis.Result;
using CarLoan.Application.Contract.Emprestimos.Interfaces;
using CarLoan.Application.Query.Emprestimos.Request;
using CarLoan.Domain.Entities;
using MediatR;
namespace CarLoan.Application.Query.Emprestimos.Handlers;

public class GetEmprestimoByIdQueryHandler : IRequestHandler<GetEmprestimoByIdQuery, Result<EmprestimoQueryModel>>
{
    private readonly IEmprestimoReadOnlyRepository _service;

    public GetEmprestimoByIdQueryHandler(IEmprestimoReadOnlyRepository service)
    {
        _service = service;
    }

    public async Task<Result<EmprestimoQueryModel>> Handle(GetEmprestimoByIdQuery request, CancellationToken cancellationToken)
    {
        var emprestimo = await _service.GetByIdAsync(request.EmprestimoId);

        return Result.Success(emprestimo);
    }
}
