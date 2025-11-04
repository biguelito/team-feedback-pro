using Feedback.BuildingBlocks.Infrastructure;
using Feedback.Modules.Messages.Application.Configuration.Commands;
using Feedback.Modules.Messages.Application.Contracts;

namespace Feedback.Modules.Messages.Infrastructure.Configuration.Processing
{
    internal class UnitOfWorkCommandHandlerDecorator<T> : ICommandHandler<T>
        where T : ICommand
    {
        private readonly ICommandHandler<T> _decorated; 
        private readonly IUnitOfWork _unitOfWork;

        public UnitOfWorkCommandHandlerDecorator(
            ICommandHandler<T> decorated,
            IUnitOfWork unitOfWork)
        {
            _decorated = decorated;                
            _unitOfWork = unitOfWork;                    
        }   

        public async Task Handle(T command, CancellationToken cancellationToken)
        {
            await _decorated.Handle(command, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
        }
    }
}