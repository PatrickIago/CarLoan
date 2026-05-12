using CarLoan.Domain.Entities;

namespace CarLoan.Application.Contract.Usuarios.Interfaces;

public interface IUsuarioWriteOnlyService
{
    Task<int> CreateAsync(Usuario usuario);
    Task<bool> UpdateAsync(Usuario usuario);
    Task<bool> DeleteAsync(int id);
}
