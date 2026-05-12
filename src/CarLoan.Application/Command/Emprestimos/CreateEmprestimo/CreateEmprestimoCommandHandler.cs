using Ardalis.Result;
using MediatR;
using CarLoan.Application.Contract.Emprestimos.Interfaces;

namespace CarLoan.Application.Command.Emprestimos.CreateEmprestimo;

public class CreateEmprestimoCommandHandler
    : IRequestHandler<CreateEmprestimoCommand, Result<int>>
{
    private readonly IEmprestimoWriteOnlyRepository _service;

    public CreateEmprestimoCommandHandler(IEmprestimoWriteOnlyRepository service)
    {
        _service = service;
    }

    public async Task<Result<int>> Handle(
        CreateEmprestimoCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var id = await _service.CreateAsync(
                request.ClienteId,
                request.VeiculoId,
                request.DataInicio,
                request.DataPrevistaDevolucao
            );

            return Result.Success(id);
        }
        catch (Exception ex)
        {
            return Result.Error(ex.Message);
        }
    }
}