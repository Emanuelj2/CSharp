namespace CommandBus.Messaging.Behaviors
{
    public sealed class LoggingBehavior<TCommand, TResult>: ICommandPipelineBehavior<TCommand, TResult>
    {
        private readonly ILogger<LoggingBehavior<TCommand, TResult>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TCommand, TResult>> logger)
        {
            _logger = logger;
        }
        
        public async Task<TResult> HandleAsync(
            TCommand command,
            Func<Task<TResult>> next,
            CancellationToken cancellationToken = default)
        {
            var name = typeof(TCommand).Name;
            var service = typeof(TCommand).Namespace?.Split('.').LastOrDefault() ?? "UnknownService";
            _logger.LogInformation("[{Service}] Handling {CommandName}", service, name);

            try
            {
                var result = await next();
                _logger.LogInformation("[{Service}] Handling {CommandName}", service, name);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{Service}] Error handling command {CommandName}", service, name);
                throw;
            }
        }
    }
}
