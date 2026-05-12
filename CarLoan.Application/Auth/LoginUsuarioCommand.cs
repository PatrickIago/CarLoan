using Ardalis.Result;
using MediatR;
public class LoginUsuarioCommand : IRequest<Result<string>>
{
    public string Email { get; set; }
    public string Senha { get; set; }
}