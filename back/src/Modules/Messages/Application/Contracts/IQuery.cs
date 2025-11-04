using MediatR;

namespace Feedback.Modules.Messages.Application.Contracts
{
    public interface IQuery<out TResult> : IRequest<TResult>
    {
    }
}