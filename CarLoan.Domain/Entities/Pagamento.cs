namespace CarLoan.Domain.Entities;

public class Pagamento
{
    public int Id { get; set; }

    // Emprestimo
    public int EmprestimoId { get; set; }
    public Emprestimo Emprestimo { get; set; } = null!;

    public decimal Valor { get; set; }
    public DateTime DataPagamento { get; set; }

    public bool Confirmado { get; set; } = true;
}
