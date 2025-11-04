using MediatR;
using Feedback.Modules.Messages.Application.Contracts;

namespace Feedback.Modules.Messages.Application.Configuration.Queries
{
    public interface IQueryHandler<in TQuery, TResult> :
        IRequestHandler<TQuery, TResult>
        where TQuery : IQuery<TResult>
    {    
    }
}