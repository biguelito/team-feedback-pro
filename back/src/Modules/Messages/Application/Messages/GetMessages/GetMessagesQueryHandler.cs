using Feedback.Modules.Messages.Application.Configuration.Queries;
using Feedback.Modules.Messages.Domain.Messages;

namespace Feedback.Modules.Messages.Application.Messages.GetMessages
{
    public class GetMessagesQueryHandler : IQueryHandler<GetMessagesQuery, List<MessagesDto>>
    {
        private readonly IMessagesProvider _messagesProvider;
        
        public GetMessagesQueryHandler(IMessagesProvider messagesProvider)
        {
            _messagesProvider = messagesProvider;
        }

        public async Task<List<MessagesDto>> Handle(GetMessagesQuery request, CancellationToken cancellationToken)
        {
            List<Message> messages = (await _messagesProvider.GetAsync()).ToList();
            List<MessagesDto> messagesDto = messages
                .Select(message => new MessagesDto(message.Id, message.Content))
                .ToList();
            return messagesDto;
        }
    }
}