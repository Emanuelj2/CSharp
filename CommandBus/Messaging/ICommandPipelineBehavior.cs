namespace CommandBus.Messaging
{
    public interface ICommandPipelineBehavior<TCommand, TResult>
    {
        Task<TResult> HandleAsync(
            TCommand command,
            Func<Task<TResult>> next,
            CancellationToken cancellationToken = default
            );
    }
}
