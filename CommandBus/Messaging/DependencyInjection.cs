using System.Reflection;

namespace CommandBus.Messaging
{
    public static class DependencyInjection
    {
        //Registers the command bus and auto-scans the given assembly (or the calling
        // assembly) for all ICommandHandler and ICommandPipelineBehavior implementations      
        public static IServiceCollection AddCommandBus(
            this IServiceCollection services,
            Assembly? assembly = null)
        {
            assembly ??= Assembly.GetCallingAssembly();

            services.AddSingleton<ICommandBus, CommandBus>();

            var types = assembly.GetTypes()
                .Where(t => t is { IsAbstract: false, IsInterface: false });

            foreach (var type in types)
            {
                foreach (var @interface in type.GetInterfaces().Where(i => i.IsGenericType))
                {
                    var defenition = @interface.GetGenericTypeDefinition();

                    if (defenition == typeof(ICommandHandler<>) ||
                        defenition == typeof(ICommandHandler<,>) ||
                        defenition == typeof(ICommandPipelineBehavior<,>))
                    {
                        services.AddScoped(@interface, type);
                    }
                }
            }
            return services;
        }
    }
}
