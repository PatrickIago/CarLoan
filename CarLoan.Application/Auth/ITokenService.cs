using CarLoan.Domain.Entities;
namespace CarLoan.Application.Auth;

public interface ITokenService
{
    string GenerateToken(Usuario usuario);
}
