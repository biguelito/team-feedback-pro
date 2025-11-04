using Autofac;
using Feedback.Modules.Messages.Infrastructure.Configuration.DataAccess;
using Feedback.Modules.Messages.Infrastructure.Configuration.Mediator;
using Feedback.Modules.Messages.Infrastructure.Configuration.Messages;
using Feedback.Modules.Messages.Infrastructure.Configuration.Processing;

namespace Feedback.Modules.Messages.Infrastructure
{
    public class MessagesStartup
    {
        private static IContainer _container;

        public static void Initialize(
            string connectionString   
        )
        {
            ConfigureCompositionRoot(connectionString);
        }

        private static void ConfigureCompositionRoot(
            string connectionString
        )
        {
            var containerBuilder = new ContainerBuilder();

            containerBuilder.RegisterModule(new DataAccessRepositoryModule(connectionString));
            containerBuilder.RegisterModule(new DataAccessProviderModule(connectionString));
            containerBuilder.RegisterModule(new ProcessingModule());
            containerBuilder.RegisterModule(new MediatorModule());
            containerBuilder.RegisterModule(new MessagesAutofacModule());

            _container = containerBuilder.Build();

            MessagesCompositionRoot.SetContainer(_container);
        }
    }
}