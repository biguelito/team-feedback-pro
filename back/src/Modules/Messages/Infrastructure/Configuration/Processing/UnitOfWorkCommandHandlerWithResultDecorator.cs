using Feedback.BuildingBlocks.Infrastructure;
using Feedback.Modules.Messages.Application.Configuration.Commands;
using Feedback.Modules.Messages.Application.Contracts;

namespace Feedback.Modules.Messages.Infrastructure.Configuration.Processing
{
    internal class UnitOfWorkCommandHandlerWithResultDecorator<T, TResult> : ICommandHandler<T, TResult>
        where T : ICommand<TResult>
    {
        private readonly ICommandHandler<T, TResult> _decorated; 
        private readonly IUnitOfWork _unitOfWork;
        private readonly MessagesContext _context;        

        public UnitOfWorkCommandHandlerWithResultDecorator(
            ICommandHandler<T, TResult> decorated,
            IUnitOfWork unitOfWork,
            MessagesContext context)
        {
            _decorated = decorated;                
            _unitOfWork = unitOfWork;                    
            _context = context;                
        }   

        public async Task<TResult> Handle(T command, CancellationToken cancellationToken)
        {
            var result = await _decorated.Handle(command, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return result;
        }
    }
}