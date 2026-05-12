using Ardalis.Result;
using CarLoan.Application.Contract.Clientes.Interfaces;
using CarLoan.Application.Contract.Veiculos;
using MediatR;

namespace CarLoan.Application.Command.Veiculos.DeleteVeiculo;

public class DeleteVeiculoCommandHandler : IRequestHandler<DeleteVeiculoCommand, Result<bool>>
{
    private readonly IVeiculoWriteOnlyService _service;

    public DeleteVeiculoCommandHandler(IVeiculoWriteOnlyService service)
    {
        _service = service;
    }
    public async Task<Result<bool>> Handle(DeleteVeiculoCommand request, CancellationToken cancellationToken)
    {
        var result = await _service.DeleteAsync(request.Id);

        if (!result)
            return Result.NotFound("Veiculo não encontrado");

        return Result.Success(true);
    }
}
