using Ardalis.Result;
using CarLoan.Application.Contract.Usuarios.Interfaces;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Application.Query.Usuarios.Request;
using MediatR;

namespace CarLoan.Application.Query.Usuarios.Handlers
{
    public class GetUsuariosQueryHandler : IRequestHandler<GetUsuariosQuery, Result<List<UsuarioQueryModel>>>
    {
        private readonly IUsuarioReadOnlyRepository _service;

        public GetUsuariosQueryHandler(IUsuarioReadOnlyRepository service)
        {
            _service = service;
        }

        public async Task<Result<List<UsuarioQueryModel>>> Handle(GetUsuariosQuery request, CancellationToken cancellationToken)
        {
            var usuarios = await _service.GetUsuariosAsync();

            return Result.Success(usuarios);
        }
    }
}