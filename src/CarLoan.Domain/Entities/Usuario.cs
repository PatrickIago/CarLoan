using CarLoan.Domain.Enumerados;
namespace CarLoan.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string SenhaHash { get; set; }
    public RoleUsuario Role { get; set; } = RoleUsuario.User;
    public bool Ativo { get; set; } = true;
}
