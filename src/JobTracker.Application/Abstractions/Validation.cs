namespace JobTracker.Application.Abstractions;

/// <summary>Valida a entrada de um comando antes do handler (aplicado por decorator).</summary>
public interface IValidator<in TCommand>
{
    IEnumerable<ValidationError> Validate(TCommand command);
}

/// <param name="Field">Nome do campo, como o cliente o envia (camelCase).</param>
/// <param name="Message">Mensagem em pt-BR para exibir à pessoa.</param>
public sealed record ValidationError(string Field, string Message);

public sealed class ValidationException(IReadOnlyList<ValidationError> errors)
    : Exception("A entrada do caso de uso é inválida.")
{
    public IReadOnlyList<ValidationError> Errors { get; } = errors;
}

internal sealed class ValidationCommandHandlerDecorator<TCommand, TResult>(
    ICommandHandler<TCommand, TResult> inner,
    IEnumerable<IValidator<TCommand>> validators) : ICommandHandler<TCommand, TResult>
{
    public Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var errors = validators.SelectMany(v => v.Validate(command)).ToList();
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        return inner.HandleAsync(command, cancellationToken);
    }
}
