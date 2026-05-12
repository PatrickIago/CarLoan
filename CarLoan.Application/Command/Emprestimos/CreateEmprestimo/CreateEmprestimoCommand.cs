using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Command.Emprestimos.CreateEmprestimo;

public class CreateEmprestimoCommand : IRequest<Result<int>>
{
    public int ClienteId { get; set; }
    public int VeiculoId { get; set; }

    public DateTime DataInicio { get; set; }
    public DateTime DataPrevistaDevolucao { get; set; }
}