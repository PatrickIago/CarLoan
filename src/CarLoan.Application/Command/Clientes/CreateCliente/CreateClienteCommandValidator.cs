using FluentValidation;

namespace CarLoan.Application.Command.Clientes.CreateCliente;

public class CreateClienteCommandValidator : AbstractValidator<CreateClienteCommand>
{
    public CreateClienteCommandValidator()
    {
        RuleFor(c => c.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MaximumLength(150).WithMessage("Nome deve ter no máximo 150 caracteres");

        RuleFor(c => c.Cpf)
            .NotEmpty().WithMessage("CPF é obrigatório")
            .Length(11).WithMessage("CPF deve conter 11 caracteres")
            .Matches(@"^\d{11}$").WithMessage("CPF deve conter apenas números");
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email é obrigatório")
            .EmailAddress().WithMessage("Email inválido")
            .MaximumLength(150).WithMessage("Email deve ter no máximo 150 caracteres");

        RuleFor(c => c.Telefone)
            .NotEmpty().WithMessage("Telefone é obrigatório")
            .Matches(@"^\d{10,11}$").WithMessage("Telefone deve conter 10 ou 11 números");

        RuleFor(c => c.DataNascimento)
            .NotEmpty().WithMessage("Data de nascimento é obrigatória")
            .LessThan(DateTime.Now).WithMessage("Data de nascimento deve ser no passado")
            .Must(SerMaiorDeIdade).WithMessage("Cliente deve ter pelo menos 18 anos");
    }

    private bool SerMaiorDeIdade(DateTime dataNascimento)
    {
        var idade = DateTime.Now.Year - dataNascimento.Year;

        if (dataNascimento.Date > DateTime.Now.AddYears(-idade))
            idade--;

        return idade >= 18;
    }
}
