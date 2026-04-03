using EFitness.Application.Abstractions;
using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EFitness.API.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IAppDbContext _db;             
        private readonly IPushNotificationService _notifs;

        public ChatHub(IAppDbContext db, IPushNotificationService notifs) 
        {
            _db = db;    
            _notifs = notifs;   
        }

        private int GetCurrentUserId()
        {
            var userIdString = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
            {
                throw new HubException("User id is missing in token.");
            }

            return int.Parse(userIdString);
        }

        private string? GetCurrentUserRole() 
        {
            return Context.User?.FindFirstValue(ClaimTypes.Role); 
        }

        public async Task JoinChat()
        {
            var userId = GetCurrentUserId();

            await Groups.AddToGroupAsync(Context.ConnectionId, userId.ToString());
        }

        public async Task SendMessage(int receiverId, string message)
        {
            var senderId = GetCurrentUserId();
            var role = GetCurrentUserRole();

            if (string.IsNullOrWhiteSpace(message))
                return;

            int memberId = 0;      
            int trainerId = 0;     
            bool isFromMember = false; 

            if (role == "Member") 
            {
                var member = await _db.Members
                    .SingleAsync(m => m.UserId == senderId);    

                var trainer = await _db.Trainers
                    .SingleAsync(t => t.UserId == receiverId);  

                memberId = member.MemberId;   
                trainerId = trainer.TrainerId; 
                isFromMember = true;          
            }
            else if (role == "Trainer")
            {
                var trainer = await _db.Trainers
                    .SingleAsync(t => t.UserId == senderId);     

                var member = await _db.Members
                    .SingleAsync(m => m.UserId == receiverId);  

                memberId = member.MemberId;   
                trainerId = trainer.TrainerId; 
                isFromMember = false;         
            }
            else
            {
                throw new HubException("Only Member or Trainer can send messages."); 
            }

            var entity = new ChatMessageEntity  
            {
                MemberId = memberId,         
                TrainerId = trainerId,        
                Content = message,             
                SentAt = DateTime.UtcNow,      
                IsFromMember = isFromMember,   
                IsRead = false                 
            };

            _db.ChatMessages.Add(entity);     
            await _db.SaveChangesAsync();      

            var payload = new
            {
                MessageId = entity.MessageId,      
                MemberId = entity.MemberId,       
                TrainerId = entity.TrainerId,     
                SenderUserId = senderId,           
                ReceiverUserId = receiverId,       
                Text = message,
                SentAt = entity.SentAt,
                IsFromMember = entity.IsFromMember 
            };

            await Clients.Group(receiverId.ToString()).SendAsync("ReceiveMessage", payload);
            await Clients.Group(senderId.ToString()).SendAsync("ReceiveMessage", payload);

            
            await SendNewMessageNotification(receiverId, message); 
        }

        
        private async Task SendNewMessageNotification(int receiverUserId, string message) 
        {
            var body = message.Length > 80 ? message[..80] + "..." : message;

            var user = await _db.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(u => u.UserId == receiverUserId);  

            var title = "New message in chat";                           

            if (user is not null)                                        
            {
                title = $"New message for {user.FirstName} {user.LastName}"; 
            }

            var tokens = await _db.UserDeviceTokens                            
                .Where(t => t.UserId == receiverUserId && t.IsActive)          
                .Select(t => t.Token)                                          
                .ToListAsync();

            if (tokens.Count == 0)                                             
                return;                                                        

            foreach (var token in tokens)                                       
            {
                try
                {
                    await _notifs.SendToTokenAsync(token, title, body);         
                }
                catch
                {

                }
            }
        }

        public async Task SendTyping(int receiverUserId)
        {
            var senderId = GetCurrentUserId();

            await Clients.Group(receiverUserId.ToString())
                         .SendAsync("ReceiveTyping", new
                         {
                             SenderId = senderId,
                             Timestamp = DateTime.UtcNow
                         });
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}
