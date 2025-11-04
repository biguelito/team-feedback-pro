namespace Feedback.API.Modules.Messages.Requests
{
    public class CreateMessageRequest
    {
        public string Content { get; set; }
        public Guid UserId { get; set; }
    }
}