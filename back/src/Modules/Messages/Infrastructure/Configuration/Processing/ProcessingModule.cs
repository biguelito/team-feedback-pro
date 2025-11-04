using Autofac;
using MediatR;
using Feedback.BuildingBlocks.Infrastructure;

namespace Feedback.Modules.Messages.Infrastructure.Configuration.Processing
{
    internal class ProcessingModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<UnitOfWork>()
                .As<IUnitOfWork>()
                .InstancePerLifetimeScope();

            builder.RegisterGenericDecorator(
                typeof(UnitOfWorkCommandHandlerDecorator<>),
                typeof(IRequestHandler<>),
                context => context.ImplementationType.FullName.EndsWith("CommandHandler"));
            
            builder.RegisterGenericDecorator(
                typeof(UnitOfWorkCommandHandlerWithResultDecorator<,>),
                typeof(IRequestHandler<,>),
                context => context.ImplementationType.FullName.EndsWith("CommandHandler"));
        }
    }
}