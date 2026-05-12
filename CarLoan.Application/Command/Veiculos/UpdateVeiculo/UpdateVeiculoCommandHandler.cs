using Ardalis.Result;
using MediatR;
using CarLoan.Domain.Entities;
using FluentValidation;
using CarLoan.Application.Contract.Veiculos;

namespace CarLoan.Application.Command.Veiculos.UpdateVeiculo;

public class UpdateVeiculoCommandHandler : IRequestHandler<UpdateVeiculoCommand, Result<bool>>
{
    private readonly IVeiculoWriteOnlyService _repository;
    private readonly IValidator<UpdateVeiculoCommand> _validator;

    public UpdateVeiculoCommandHandler(
        IVeiculoWriteOnlyService repository,
        IValidator<UpdateVeiculoCommand> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<Result<bool>> Handle(UpdateVeiculoCommand request, CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            return Result.Invalid(validation.Errors.Select(e =>
                new ValidationError
                {
                    Identifier = e.PropertyName,
                    ErrorMessage = e.ErrorMessage
                }).ToList());
        }

        var placa = request.Placa.ToUpper().Trim();

        var veiculo = new Veiculo
        {
            Id = request.Id,
            Marca = request.Marca,
            Modelo = request.Modelo,
            Placa = placa,
            Ano = request.Ano,
            ValorDiaria = request.ValorDiaria,
            ImagemUrl = request.ImagemUrl,
            Status = request.Status,
            Ativo = request.Ativo
        };

        var updated = await _repository.UpdateAsync(veiculo);

        if (!updated)
            return Result.NotFound();

        return Result.Success(true);
    }
}