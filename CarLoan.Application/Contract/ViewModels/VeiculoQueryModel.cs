using CarLoan.Domain.Enumerados;
namespace CarLoan.Application.Contract.ViewModels;
public class VeiculoQueryModel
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
}
