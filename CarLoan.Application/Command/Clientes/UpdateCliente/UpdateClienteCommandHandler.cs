using Ardalis.Result;
using CarLoan.Application.Contract.Clientes.Interfaces;
using CarLoan.Domain.Entities;
using FluentValidation;
using MediatR;

namespace CarLoan.Application.Command.Clientes.UpdateCliente;

public class UpdateClienteCommandHandler : IRequestHandler<UpdateClienteCommand, Result<bool>>
{
    private readonly IClienteWriteOnlyRepository _service;
    private readonly IValidator<UpdateClienteCommand> _validator;

    public UpdateClienteCommandHandler(
        IClienteWriteOnlyRepository service,
        IValidator<UpdateClienteCommand> validator)
    {
        _service = service;
        _validator = validator;
    }

    public async Task<Result<bool>> Handle(UpdateClienteCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            return Result.Invalid(validationResult.Errors.Select(e =>
                new ValidationError
                {
                    Identifier = e.PropertyName,
                    ErrorMessage = e.ErrorMessage
                }).ToList());

        var cliente = new Cliente
        {
            Id = request.Id,
            Nome = request.Nome,
            Cpf = request.Cpf,
            Email = request.Email,
            Telefone = request.Telefone,
            DataNascimento = request.DataNascimento,
            Ativo = request.Ativo
        };

        var atualizado = await _service.UpdateAsync(cliente);

        if (!atualizado)
            return Result.NotFound("Cliente não encontrado");

        return Result.Success(true);
    }
}