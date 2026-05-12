using CarLoan.Domain.Enumerados;
namespace CarLoan.Application.Contract.ViewModels;

public class UsuarioQueryModel
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public RoleUsuario Role { get; set; }
    public bool Ativo { get; set; } = true;


    public UsuarioQueryModel(int id, string nome, string email, string senhaHash, RoleUsuario role)
    {
        Id = id;
        Nome = nome;
        Email = email;
        Role = role;
    }
}
