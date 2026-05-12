using Ardalis.Result;
using CarLoan.Application.Contract.Usuarios.Interfaces;
using CarLoan.Domain.Entities;
using MediatR;

namespace CarLoan.Application.Command.Usuarios.UpdateUsuario;

public class UpdateUsuarioCommandHandler : IRequestHandler<UpdateUsuarioCommand, Result<bool>>
{
    private readonly IUsuarioWriteOnlyService _service;

    public UpdateUsuarioCommandHandler(IUsuarioWriteOnlyService service)
    {
        _service = service;
    }

    public async Task<Result<bool>> Handle(UpdateUsuarioCommand request, CancellationToken cancellationToken)
    {
        var usuario = new Usuario
        {
            Id = request.Id,
            Nome = request.Nome,
            Email = request.Email,
            SenhaHash = request.Senha
        };

        return await _service.UpdateAsync(usuario);
    }
}