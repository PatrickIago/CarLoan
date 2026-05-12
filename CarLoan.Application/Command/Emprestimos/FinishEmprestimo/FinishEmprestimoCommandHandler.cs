using Ardalis.Result;
using CarLoan.Application.Command.Emprestimos.FinishEmprestimo;
using CarLoan.Application.Contract.Emprestimos.Interfaces;
using MediatR;
public class FinishEmprestimoCommandHandler
    : IRequestHandler<FinishEmprestimoCommand, Result<bool>>
{
    private readonly IEmprestimoWriteOnlyRepository _service;

    public FinishEmprestimoCommandHandler(IEmprestimoWriteOnlyRepository service)
    {
        _service = service;
    }

    public async Task<Result<bool>> Handle(FinishEmprestimoCommand request, CancellationToken cancellationToken)
    {
        var result = await _service.FinalizarAsync(request.Id);

        if (!result)
            return Result.Error("Empréstimo não encontrado");

        return Result.Success(true);
    }
}