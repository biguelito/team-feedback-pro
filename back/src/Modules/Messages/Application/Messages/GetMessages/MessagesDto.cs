namespace Feedback.Modules.Messages.Application.Messages.GetMessages
{
    public class MessagesDto
    {
        public Guid Id { get; set; }
        public string? Content { get; set; }

        public MessagesDto(Guid id, string? content)
        {
            Id = id;
            Content = content;
        }
    }
}