using Ardalis.Result;
using CarLoan.Application.Contract.Clientes.Interfaces;
using CarLoan.Domain.Entities;
using FluentValidation;
using MediatR;

namespace CarLoan.Application.Command.Clientes.CreateCliente;

public class CreateClienteCommandHandler : IRequestHandler<CreateClienteCommand, Result<int>>
{
    private readonly IClienteWriteOnlyRepository _service;
    private readonly IValidator<CreateClienteCommand> _validator;

    public CreateClienteCommandHandler(
        IClienteWriteOnlyRepository service,
        IValidator<CreateClienteCommand> validator)
    {
        _service = service;
        _validator = validator;
    }

    public async Task<Result<int>> Handle(CreateClienteCommand request, CancellationToken cancellationToken)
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
            Nome = request.Nome,
            Cpf = request.Cpf,
            Email = request.Email,
            Telefone = request.Telefone,
            DataNascimento = request.DataNascimento,
            Ativo = request.Ativo
        };

        var id = await _service.CreateAsync(cliente);
        return Result.Success(id);
    }
}