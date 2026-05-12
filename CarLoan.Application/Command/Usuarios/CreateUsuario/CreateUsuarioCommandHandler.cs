using Ardalis.Result;
using CarLoan.Application.Contract.Usuarios.Interfaces;
using CarLoan.Domain.Entities;
using CarLoan.Domain.Enumerados;
using MediatR;

namespace CarLoan.Application.Command.Usuarios.CreateUsuario;

public class CreateUsuarioCommandHandler : IRequestHandler<CreateUsuarioCommand, Result<int>>
{
    private readonly IUsuarioWriteOnlyService _service;

    public CreateUsuarioCommandHandler(IUsuarioWriteOnlyService service)
    {
        _service = service;
    }

    public async Task<Result<int>> Handle(CreateUsuarioCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var usuario = new Usuario
            {
                Nome = request.Nome,
                Email = request.Email,
                SenhaHash = request.Senha,
                Role = RoleUsuario.User

            };

            var id = await _service.CreateAsync(usuario);

            return Result.Success(id);
        }
        catch (Exception ex)
        {
            return Result.Error(ex.Message);
        }
    }
}