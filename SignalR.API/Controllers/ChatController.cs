using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRTestBackend.DTOs;

namespace SignalRTestBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IHubContext<Hubs.ChatHub> _hubContext;

    public ChatController(IHubContext<Hubs.ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    [HttpPost("ping")]
    public IActionResult Ping()
    {
        return Ok("Server is alive");
    }

    [HttpPost("broadcast")]
    public async Task<IActionResult> Broadcast([FromBody] MessageDto messageDto)
    {
        await _hubContext.Clients.All.SendAsync("ReceiveMessage", messageDto.User, messageDto.Message);

        return Ok(new
        {
            Status = "Message sent",
            User = messageDto.User,
            Message = messageDto.Message
        });
    }
}
