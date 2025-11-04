using Feedback.Modules.Messages.Application.Contracts;

namespace Feedback.Modules.Messages.Application.Messages.CreateMessage
{
    public class CreateMessageCommand : CommandBase
    {
        public string Content { get; set; }
        public Guid UserId { get; set; }

        public CreateMessageCommand(string content, Guid userId)
        {
            Content = content;
            UserId = userId;
        }
    }
}