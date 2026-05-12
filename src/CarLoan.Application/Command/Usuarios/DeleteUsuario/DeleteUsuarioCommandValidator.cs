using FluentValidation;

namespace CarLoan.Application.Command.Usuarios.DeleteUsuario;

public class DeleteUsuarioCommandValidator : AbstractValidator<DeleteUsuarioCommand>
{
    public DeleteUsuarioCommandValidator()
    {
        RuleFor(u => u.Id)
            .NotEmpty()
            .WithMessage("O Id deve ser informado");
    }
}
