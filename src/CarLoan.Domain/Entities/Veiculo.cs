using CarLoan.Domain.Enumerados;

namespace CarLoan.Domain.Entities;

public class Veiculo
{
    public int Id { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public string Placa { get; set; }
    public int Ano { get; set; }
    public string ImagemUrl { get; set; }
    public decimal ValorDiaria { get; set; }

    public StatusVeiculo Status { get; set; } = StatusVeiculo.Disponivel;

    public bool Ativo { get; set; } = true;

    // Navegação
    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();

    public Veiculo() { }

}
