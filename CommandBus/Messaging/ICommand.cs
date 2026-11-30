namespace CommandBus.Messaging
{
    //interface that does not return a result
    public interface ICommand
    {
    }

    //interface that returns a result/value
    public interface ICommand<TResult>
    {
    }
}
