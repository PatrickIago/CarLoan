using Ardalis.Result;
using MediatR;
using CarLoan.Domain.Entities;
using FluentValidation;
using CarLoan.Application.Contract.Veiculos;

namespace CarLoan.Application.Command.Veiculos.CreateVeiculo;

public class CreateVeiculoCommandHandler : IRequestHandler<CreateVeiculoCommand, Result<int>>
{
    private readonly IVeiculoWriteOnlyService _repository;
    private readonly IValidator<CreateVeiculoCommand> _validator;

    public CreateVeiculoCommandHandler(
        IVeiculoWriteOnlyService repository,
        IValidator<CreateVeiculoCommand> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<Result<int>> Handle(CreateVeiculoCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.Errors.Select(e =>
                new ValidationError
                {
                    Identifier = e.PropertyName,
                    ErrorMessage = e.ErrorMessage
                }).ToList());
        }

        var placa = request.Placa.ToUpper().Trim();

        var veiculo = new Veiculo
        {
            Marca = request.Marca,
            Modelo = request.Modelo,
            Placa = placa,
            Ano = request.Ano,
            ValorDiaria = request.ValorDiaria,
            ImagemUrl = request.ImagemUrl,
            Status = request.Status,
            Ativo = request.Ativo
        };

        var id = await _repository.CreateAsync(veiculo);

        return Result.Success(id);
    }
}