using Microsoft.Extensions.DependencyInjection;

namespace CommandBus.Messaging.Behaviors;

public sealed class ValidationBehavior<TCommand, TResult> : ICommandPipelineBehavior<TCommand, TResult>
{
    private readonly IEnumerable<ICommandValidator<TCommand>> _validators;

    public ValidationBehavior(IEnumerable<ICommandValidator<TCommand>> validators)
    {
        _validators = validators;
    }

    public async Task<TResult> HandleAsync(
        TCommand command,
        Func<Task<TResult>> next,
        CancellationToken cancellationToken = default)
    {
        var errors = _validators
            .SelectMany(v => v.Validate(command))
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .ToList();

        if (errors.Count > 0)
        {
            throw new CommandValidationException(errors);
        }

        return await next();
    }
}

public sealed class CommandValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public CommandValidationException(IReadOnlyList<string> errors)
        : base("Command validation failed: " + string.Join("; ", errors))
    {
        Errors = errors;
    }
}