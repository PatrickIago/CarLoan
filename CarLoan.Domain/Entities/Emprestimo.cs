using CarLoan.Domain.Enumerados;

namespace CarLoan.Domain.Entities;

public class Emprestimo
{
    public int Id { get; set; }

    // Cliente
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; }

    // Veiculo
    public int VeiculoId { get; set; }
    public Veiculo Veiculo { get; set; }

    // Datas
    public DateTime DataInicio { get; set; }
    public DateTime DataPrevistaDevolucao { get; set; }
    public DateTime? DataDevolucao { get; set; }

    public int DuracaoDias { get; set; }

    // Valor
    public decimal ValorDiaria { get; set; }
    public decimal ValorTotal { get; set; }
    public bool Pago { get; set; } = false;

    public StatusEmprestimo Status { get; set; } = StatusEmprestimo.Ativo;

    // Navegação
    public ICollection<Pagamento> Pagamentos { get; set; } = new List<Pagamento>();
}
