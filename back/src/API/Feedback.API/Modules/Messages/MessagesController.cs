using Feedback.API.Modules.Messages.Requests;
using Feedback.Modules.Messages.Application.Contracts;
using Feedback.Modules.Messages.Application.Messages.CreateMessage;
using Feedback.Modules.Messages.Application.Messages.GetMessages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Feedback.API.Modules.Messages
{
    [ApiController]
    [Route("messages")]
    public class MessagesController : ControllerBase
    {
        private readonly IMessagesModule _messagesModule;

        public MessagesController(IMessagesModule messagesModule)
        {
            _messagesModule = messagesModule;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(MessagesDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTest()
        {
            List<MessagesDto> messages = await _messagesModule.ExecuteQueryAsync(
                new GetMessagesQuery()
            );
            return Ok(messages);
        }

        [HttpPost("create")]   
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CreateMessageRequest request)
        {
            CreateMessageCommand command = new CreateMessageCommand(request.Content, request.UserId); 
            await _messagesModule.ExecuteCommandAsync(command);
            return Created();
        }
    }
}