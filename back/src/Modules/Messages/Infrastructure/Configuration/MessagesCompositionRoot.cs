using Autofac;

namespace Feedback.Modules.Messages.Infrastructure
{
    internal static class MessagesCompositionRoot
    {
        private static IContainer _container;
        
        internal static void SetContainer(IContainer container)
        {
            _container = container;
        }

        internal static ILifetimeScope BeginLifetimeScope()
        {
            return _container.BeginLifetimeScope();
        }
    }
}