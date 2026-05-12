public class PagamentoQueryModel
{
    public int Id { get; set; }

    public int EmprestimoId { get; set; }

    public decimal Valor { get; set; }
    public DateTime DataPagamento { get; set; }

    public bool Confirmado { get; set; }

    // Front
    public string ClienteNome { get; set; }
    public string ClienteCpf { get; set; }
    public string VeiculoModelo { get; set; }
    public string VeiculoPlaca { get; set; }
}