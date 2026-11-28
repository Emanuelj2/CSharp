namespace CommandBus.Messaging
{
    public readonly struct Unit
    {
        //Represents "no return value" — lets void and result commands share one pipeline.
        public static readonly Unit Value = new Unit();
    }
}
