using CarLoan.Application.Contract.Usuarios.Interfaces;
using CarLoan.Domain.Entities;
using CarLoan.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CarLoan.Infra.CommandStore;

public class UsuarioWriteOnlyRepository : IUsuarioWriteOnlyService
{
    private readonly AppDbContext _context;

    public UsuarioWriteOnlyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateAsync(Usuario usuario)
    {
        //  normaliza email
        usuario.Email = usuario.Email.ToLower().Trim();

        // valida duplicidade
        var existe = await _context.Usuarios
            .AnyAsync(u => u.Email == usuario.Email);

        if (existe)
            throw new Exception("Email já cadastrado");

        // hash da senha
        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(usuario.SenhaHash);

        usuario.Ativo = true;

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return usuario.Id;
    }

    public async Task<bool> UpdateAsync(Usuario usuario)
    {
        var usuarioDb = await _context.Usuarios.FindAsync(usuario.Id);

        if (usuarioDb == null)
            return false;

        // valida email duplicado
        var emailExiste = await _context.Usuarios
            .AnyAsync(u => u.Email == usuario.Email && u.Id != usuario.Id);

        if (emailExiste)
            throw new Exception("Email já está em uso");

        // atualiza dados
        usuarioDb.Nome = usuario.Nome;
        usuarioDb.Email = usuario.Email.ToLower().Trim();

        // tualiza senha somente se vier preenchida
        if (!string.IsNullOrEmpty(usuario.SenhaHash))
        {
            usuarioDb.SenhaHash = BCrypt.Net.BCrypt.HashPassword(usuario.SenhaHash);
        }

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return false;

        // Apenas desativa o registro
        usuario.Ativo = false;

        await _context.SaveChangesAsync();

        return true;
    }
}