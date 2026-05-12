using Ardalis.Result;
using CarLoan.Application.Contract.Emprestimos.Interfaces;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Application.Query.Emprestimos.Request;
using MediatR;

namespace CarLoan.Application.Query.Emprestimos.Handlers;

public class GetEmprestimoByCpfQueryHandler
    : IRequestHandler<GetEmprestimoByCpfQuery, Result<List<EmprestimoQueryModel>>>
{
    private readonly IEmprestimoReadOnlyRepository _service;

    public GetEmprestimoByCpfQueryHandler(IEmprestimoReadOnlyRepository service)
    {
        _service = service;
    }

    public async Task<Result<List<EmprestimoQueryModel>>> Handle(
        GetEmprestimoByCpfQuery request,
        CancellationToken cancellationToken)
    {
        var emprestimos = await _service.GetByCPFAsync(request.Cpf);

        if (emprestimos == null || !emprestimos.Any())
            return Result.NotFound("Nenhum empréstimo encontrado para este CPF");

        return Result.Success(emprestimos);
    }
}