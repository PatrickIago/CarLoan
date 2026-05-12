using Ardalis.Result;
using CarLoan.Application.Contract.Usuarios.Interfaces;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Application.Query.Usuarios.Request;
using MediatR;

namespace CarLoan.Application.Query.Usuarios.Handlers
{
    public class GetUsuarioByIdQueryHandler : IRequestHandler<GetUsuariosByIdQuery, Result<UsuarioQueryModel>>
    {
        private readonly IUsuarioReadOnlyRepository _service;

        public GetUsuarioByIdQueryHandler(IUsuarioReadOnlyRepository service)
        {
            _service = service;
        }

        public async Task<Result<UsuarioQueryModel>> Handle(GetUsuariosByIdQuery request, CancellationToken cancellationToken)
        {
            var usuario = await _service.GetByIdAsync(request.UsuarioId);

            if (usuario == null)
                return Result.NotFound("Usuário não encontrado");

            return Result.Success(usuario);
        }
    }
}