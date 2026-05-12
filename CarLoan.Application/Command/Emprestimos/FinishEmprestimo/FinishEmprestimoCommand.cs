using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Command.Emprestimos.FinishEmprestimo;

public class FinishEmprestimoCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }
}