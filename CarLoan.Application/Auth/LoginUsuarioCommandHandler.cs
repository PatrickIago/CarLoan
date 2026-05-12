using Ardalis.Result;
using CarLoan.Application.Auth;
using MediatR;

public class LoginUsuarioCommandHandler : IRequestHandler<LoginUsuarioCommand, Result<string>>
{
    private readonly IAuthService _authService;
    private readonly ITokenService _tokenService;

    public LoginUsuarioCommandHandler(IAuthService authService, ITokenService tokenService)
    {
        _authService = authService;
        _tokenService = tokenService;
    }

    public async Task<Result<string>> Handle(LoginUsuarioCommand request, CancellationToken cancellationToken)
    {
        // Valida o email/usuario
        var usuario = await _authService.GetByEmailAsync(request.Email);

        if (usuario == null)
            return Result.Error("Usuário ou senha inválidos");

        // Valida senha
        var senhaValida = BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash);

        if (!senhaValida)
            return Result.Error("Usuário ou senha inválidos");

        // Gera o token de acesso
        var token = _tokenService.GenerateToken(usuario);

        return Result.Success(token);
    }
}