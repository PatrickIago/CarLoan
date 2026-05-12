using AutoMapper;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Domain.Entities;

namespace CarLoan.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Usuario
        CreateMap<Usuario, UsuarioQueryModel>();

        // Cliente
        CreateMap<Cliente, ClienteQueryModel>();

        // Veiculo
        CreateMap<Veiculo, VeiculoQueryModel>();

        // Emprestimo 
        CreateMap<Emprestimo, EmprestimoQueryModel>()
            .ForMember(dest => dest.NomeCliente,
                opt => opt.MapFrom(src => src.Cliente.Nome))

            .ForMember(dest => dest.CpfCliente,
                opt => opt.MapFrom(src => src.Cliente.Cpf))

            .ForMember(dest => dest.MarcaVeiculo,
                opt => opt.MapFrom(src => src.Veiculo.Marca))

            .ForMember(dest => dest.ModeloVeiculo,
                opt => opt.MapFrom(src => src.Veiculo.Modelo))

            .ForMember(dest => dest.PlacaVeiculo,
                opt => opt.MapFrom(src => src.Veiculo.Placa))

            .ForMember(dest => dest.ImagemUrl,
                opt => opt.MapFrom(src => src.Veiculo.ImagemUrl));

        // Pagamento
        CreateMap<Pagamento, PagamentoQueryModel>()
            .ForMember(dest => dest.ClienteNome,
                opt => opt.MapFrom(src => src.Emprestimo.Cliente.Nome))

            .ForMember(dest => dest.ClienteCpf,
                opt => opt.MapFrom(src => src.Emprestimo.Cliente.Cpf))

            .ForMember(dest => dest.VeiculoModelo,
                opt => opt.MapFrom(src => src.Emprestimo.Veiculo.Modelo))

            .ForMember(dest => dest.VeiculoPlaca,
                opt => opt.MapFrom(src => src.Emprestimo.Veiculo.Placa));
    }
}