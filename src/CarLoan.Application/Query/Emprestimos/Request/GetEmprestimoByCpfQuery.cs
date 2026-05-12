using Ardalis.Result;
using MediatR;
using CarLoan.Application.Contract.ViewModels;

namespace CarLoan.Application.Query.Emprestimos.Request;

public class GetEmprestimoByCpfQuery : IRequest<Result<List<EmprestimoQueryModel>>>
{
    public GetEmprestimoByCpfQuery(string cpf)
    {
        Cpf = cpf;
    }

    public string Cpf { get; set; }
}