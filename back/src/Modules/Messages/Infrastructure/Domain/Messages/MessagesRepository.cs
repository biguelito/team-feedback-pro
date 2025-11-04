using Feedback.Modules.Messages.Domain.Messages;

namespace Feedback.Modules.Messages.Infrastructure.Domain.Messages
{
    public class MessagesRepository : IMessagesRepository
    {
        private readonly MessagesContext _context;

        public MessagesRepository(MessagesContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Message message)
        {
            await _context.AddAsync(message);
        }
    }
}