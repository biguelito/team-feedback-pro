namespace Feedback.Modules.Messages.Domain.Messages
{
    public interface IMessagesRepository
    {
        Task AddAsync(Message message);
    }
}