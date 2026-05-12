using CarLoan.Application.Contract.Clientes.Interfaces;
using CarLoan.Domain.Entities;
using CarLoan.Infra.Context;
namespace CarLoan.Infra.CommandStore;

public class ClienteWriteOnlyRepository : IClienteWriteOnlyRepository
{
    private readonly AppDbContext _context;

    public ClienteWriteOnlyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return cliente.Id;
    }

    public async Task<bool> UpdateAsync(Cliente cliente)
    {
        var clienteDb = await _context.Clientes.FindAsync(cliente.Id);

        if (clienteDb == null)
            return false;

        clienteDb.Nome = cliente.Nome;
        clienteDb.Cpf = cliente.Cpf;
        clienteDb.Email = cliente.Email;
        clienteDb.Telefone = cliente.Telefone;
        clienteDb.DataNascimento = cliente.DataNascimento;
        clienteDb.Ativo = cliente.Ativo;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null)
            return false;

        // Apenas desativa o registro
        cliente.Ativo = false;

        await _context.SaveChangesAsync();

        return true;
    }
}