using Autofac;
using Feedback.Modules.Messages.Application.Contracts;
using Feedback.Modules.Messages.Infrastructure.Configuration.Processing;
using MediatR;

namespace Feedback.Modules.Messages.Infrastructure
{
    public class MessagesModule : IMessagesModule
    {
        public async Task<TResult> ExecuteCommandAsync<TResult>(ICommand<TResult> command)
        {
            return await CommandsExecutor.Execute(command);
        }

        public async Task ExecuteCommandAsync(ICommand command)
        {
            await CommandsExecutor.Execute(command);
        }

        public async Task<TResult> ExecuteQueryAsync<TResult>(IQuery<TResult> query)
        {
            using (var scope = MessagesCompositionRoot.BeginLifetimeScope())
            {
                var mediator = scope.Resolve<IMediator>();
                return await mediator.Send(query);                
            }
        }
    }
}