using CarLoan.Application.Contract.ViewModels;
namespace CarLoan.Application.Contract.Usuarios.Interfaces;

public interface IUsuarioReadOnlyRepository
{
    Task<List<UsuarioQueryModel>> GetUsuariosAsync();
    Task<UsuarioQueryModel?> GetByIdAsync(int id);
}
