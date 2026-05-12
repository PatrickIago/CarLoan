using CarLoan.Domain.Enumerados;

public class EmprestimoQueryModel
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    public string NomeCliente { get; set; }
    public string CpfCliente { get; set; }

    public int VeiculoId { get; set; }
    public string MarcaVeiculo { get; set; }
    public string ModeloVeiculo { get; set; }
    public string PlacaVeiculo { get; set; }
    public string ImagemUrl { get; set; }

    public DateTime DataInicio { get; set; }
    public DateTime DataPrevistaDevolucao { get; set; }
    public DateTime? DataDevolucao { get; set; }

    public int DuracaoDias { get; set; }

    public decimal ValorDiaria { get; set; }
    public decimal ValorTotal { get; set; }

    public StatusEmprestimo Status { get; set; }
}