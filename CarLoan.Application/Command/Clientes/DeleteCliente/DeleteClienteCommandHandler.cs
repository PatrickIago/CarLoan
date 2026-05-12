using Ardalis.Result;
using CarLoan.Application.Contract.Clientes.Interfaces;
using MediatR;

namespace CarLoan.Application.Command.Clientes.DeleteCliente;

public class DeleteClienteCommandHandler : IRequestHandler<DeleteClienteCommand, Result<bool>>
{
    private readonly IClienteWriteOnlyRepository _service;

    public DeleteClienteCommandHandler(IClienteWriteOnlyRepository service)
    {
        _service = service;
    }

    public async Task<Result<bool>> Handle(DeleteClienteCommand request, CancellationToken cancellationToken)
    {
        var result = await _service.DeleteAsync(request.ClienteId);

        if (!result)
            return Result.NotFound("Cliente não encontrado");

        return Result.Success(true);
    }
}
