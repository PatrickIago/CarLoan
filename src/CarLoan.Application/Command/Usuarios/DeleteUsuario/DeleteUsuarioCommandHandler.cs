using Ardalis.Result;
using CarLoan.Application.Contract.Usuarios.Interfaces;
using MediatR;

namespace CarLoan.Application.Command.Usuarios.DeleteUsuario;

public class DeleteUsuarioCommandHandler : IRequestHandler<DeleteUsuarioCommand, Result<bool>>
{
    private readonly IUsuarioWriteOnlyService _service;

    public DeleteUsuarioCommandHandler(IUsuarioWriteOnlyService service)
    {
        _service = service;
    }

    public async Task<Result<bool>> Handle(DeleteUsuarioCommand request, CancellationToken cancellationToken)
    {
        var result = await _service.DeleteAsync(request.Id);

        if (!result)
            return Result.NotFound("Usuário não encontrado");

        return Result.Success(true);
    }
}