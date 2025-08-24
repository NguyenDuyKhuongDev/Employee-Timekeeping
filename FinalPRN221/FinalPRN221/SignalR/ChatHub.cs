using FinalPRN221.MongoDb.model;
using FinalPRN221.MongoDb.services;
using Microsoft.AspNetCore.SignalR;

namespace FinalPRN221.SignalR
{
    public class ChatHub : Hub
    {
        private readonly ChatService _chatService;

        public ChatHub(ChatService chatService)
        {
            _chatService = chatService;
        }

        /* public async Task<string> SendMessageToAll(string senderName, string message)
         {
             string error = "";
             if (message == null)
             {
                 error = "Message is null";
                 return error;
             }
             var chatMsg = new ChatMessage
             {
                 SenderName = senderName,
                 Message = message
             };
             error = await _chatService.SendMessageAsync(chatMsg);
             await Clients.All.SendAsync("ReceiveMessage", message);

             return error;
         }

         public async Task<string> SendMessageToUser(string senderName, string receiverName, string message)
         {
             string error = "";
             if (senderName == null || receiverName == null)
             {
                 error = "sender Name or receiver Name is null";
                 return error;
             }
             var chatMsg = new ChatMessage
             {
                 SenderName = senderName,
                 ReceiverName = receiverName,
                 Message = message
             };
             error = await _chatService.SendMessageAsync(chatMsg);
             await Clients.User(receiverName).SendAsync("ReceiveMessage", senderName, receiverName, message);

             return error;
         }*/
    }
}