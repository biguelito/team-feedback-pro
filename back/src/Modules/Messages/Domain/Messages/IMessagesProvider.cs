namespace Feedback.Modules.Messages.Domain.Messages
{
    public interface IMessagesProvider
    {
        Task<IEnumerable<Message>> GetAsync();  
    }
}