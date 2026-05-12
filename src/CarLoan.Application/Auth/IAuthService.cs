using CarLoan.Domain.Entities;
public interface IAuthService
{
    Task<Usuario?> GetByEmailAsync(string email);
}