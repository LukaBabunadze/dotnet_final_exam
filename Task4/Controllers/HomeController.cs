using System.Net.WebSockets;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace Task4_WebSocket.Controllers;

public class HomeController : Controller
{
    // Loads the view containing the text input and the button.
    public IActionResult Index()
    {
        return View();
    }

    // Opens a WebSocket connection. Receives text from the client,
    // reverses the characters, and sends the reversed text back.
    public async Task Chat()
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        using var webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();
        var buffer = new byte[4096];

        while (webSocket.State == WebSocketState.Open)
        {
            var receiveResult = await webSocket.ReceiveAsync(
                new ArraySegment<byte>(buffer), CancellationToken.None);

            if (receiveResult.MessageType == WebSocketMessageType.Close)
            {
                await webSocket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure,
                    "Closing",
                    CancellationToken.None);
                break;
            }

            var text = Encoding.UTF8.GetString(buffer, 0, receiveResult.Count);

            // Reverse the order of characters.
            var reversed = new string(text.Reverse().ToArray());

            var responseBytes = Encoding.UTF8.GetBytes(reversed);
            await webSocket.SendAsync(
                new ArraySegment<byte>(responseBytes, 0, responseBytes.Length),
                WebSocketMessageType.Text,
                endOfMessage: true,
                CancellationToken.None);
        }
    }
}
