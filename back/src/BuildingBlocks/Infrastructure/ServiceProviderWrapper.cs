using Autofac;

namespace Feedback.BuildingBlocks.Infrastructure
{
    public class ServiceProviderWrapper : IServiceProvider
    {
        private readonly ILifetimeScope lifetimeScope;

        public ServiceProviderWrapper(ILifetimeScope lifetimeScope)
        {
            this.lifetimeScope = lifetimeScope;   
        }

        public object? GetService(Type serviceType)
        {
            return this.lifetimeScope.ResolveOptional(serviceType);
        }
    }
}