namespace CommandBus.Messaging.Behaviors
{
    public interface ICommandValidator<in TCommand>
    {
        IEnumerable<string> Validate(TCommand command);

    }
}
