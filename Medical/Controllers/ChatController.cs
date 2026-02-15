using Medical.Application.DTOs.Chating;
using Medical.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Medical.API.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpGet("{chatSessionId}")]
        public async Task<IActionResult> GetChat(int chatSessionId)
        {
            if (chatSessionId <= 0)
                return BadRequest("Invalid chat session id");

            var messages = await _chatService.GetChatAsync(chatSessionId);

            return Ok(messages);
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _chatService.SendMessageAsync(dto);

            return Ok(new { message = "Message sent successfully" });
        }

        [HttpPut("edit")]
        public async Task<IActionResult> EditMessage([FromBody] EditMessageDto dto)
        {
            await _chatService.EditMessageAsync(dto);
            return Ok(new { message = "Message updated successfully" });
        }

        [HttpDelete("{messageId}")]
        public async Task<IActionResult> DeleteMessage(int messageId)
        {
            if (messageId <= 0)
                return BadRequest("Invalid message id");

            await _chatService.DeleteMessageAsync(messageId);
            return Ok(new { message = "Message deleted successfully" });
        }


    }
}
