using CarLoan.Application.Contract.Veiculos;
using CarLoan.Domain.Entities;
using CarLoan.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CarLoan.Infra.CommandStore;

public class VeiculoWriteOnlyRepository : IVeiculoWriteOnlyService
{
    private readonly AppDbContext _context;

    public VeiculoWriteOnlyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateAsync(Veiculo veiculo)
    {
        veiculo.Placa = veiculo.Placa.ToUpper().Trim();

        var existe = await _context.Veiculos
            .AnyAsync(v => v.Placa == veiculo.Placa);

        if (existe)
            throw new Exception("Já existe um veículo com essa placa");

        veiculo.Ativo = true;

        _context.Veiculos.Add(veiculo);
        await _context.SaveChangesAsync();

        return veiculo.Id;
    }

    public async Task<bool> UpdateAsync(Veiculo veiculo)
    {
        var veiculoDb = await _context.Veiculos.FindAsync(veiculo.Id);

        if (veiculoDb == null)
            return false;

        var placaNormalizada = veiculo.Placa.ToUpper().Trim();

        var existe = await _context.Veiculos
            .AnyAsync(v => v.Placa == placaNormalizada && v.Id != veiculo.Id);

        if (existe)
            throw new Exception("Já existe um veículo com essa placa");

        veiculoDb.Marca = veiculo.Marca;
        veiculoDb.Modelo = veiculo.Modelo;
        veiculoDb.Placa = placaNormalizada;
        veiculoDb.Ano = veiculo.Ano;
        veiculoDb.ValorDiaria = veiculo.ValorDiaria;
        veiculoDb.ImagemUrl = veiculo.ImagemUrl;
        veiculoDb.Status = veiculo.Status;
        veiculoDb.Ativo = veiculo.Ativo;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var veiculo = await _context.Veiculos.FindAsync(id);

        if (veiculo == null)
            return false;

        veiculo.Ativo = false;

        await _context.SaveChangesAsync();

        return true;
    }
}