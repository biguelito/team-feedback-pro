
using Autofac;
using Feedback.Modules.Messages.Application.Contracts;

namespace Feedback.Modules.Messages.Infrastructure.Configuration.Messages
{
    public class MessagesAutofacModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<MessagesModule>()
                .As<IMessagesModule>()
                .InstancePerLifetimeScope();
        }
    }
}