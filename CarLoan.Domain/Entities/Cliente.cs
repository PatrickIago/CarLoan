namespace CarLoan.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
    public DateTime DataNascimento { get; set; }

    public bool Ativo { get; set; } = true;

    // Navegação
    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
}
