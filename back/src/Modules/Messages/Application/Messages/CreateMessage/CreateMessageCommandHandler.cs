using Feedback.Modules.Messages.Application.Configuration.Commands;
using Feedback.Modules.Messages.Domain.Messages;

namespace Feedback.Modules.Messages.Application.Messages.CreateMessage
{
    public class CreateMessageCommandHandler : ICommandHandler<CreateMessageCommand>
    {
        private readonly IMessagesRepository _messageRepository;
        public CreateMessageCommandHandler(IMessagesRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        public async Task Handle(CreateMessageCommand request, CancellationToken cancellationToken)
        {
            Message message = new Message(Guid.NewGuid(), request.Content, request.UserId);
            await _messageRepository.AddAsync(message);
        }
    }
}