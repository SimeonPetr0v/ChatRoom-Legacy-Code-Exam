using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Results;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext dbContext;

        public MessageService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<ServiceResult> SaveMessageAsync(int roomId, string userId, string content)
        {
            bool roomExists = await this.dbContext.ChatRooms.AnyAsync(r => r.Id == roomId);
            if (!roomExists)
            {
                return ServiceResult.NotFound(ErrorMessages.RoomNotFound);
            }

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(m => m.ChatRoomId == roomId && m.ChatUserId == userId);
            if (!isMember)
            {
                return ServiceResult.Forbidden(ErrorMessages.NotRoomMember);
            }

            this.dbContext.Messages.Add(new Message
            {
                Content = content,
                ChatRoomId = roomId,
                OwnerId = userId,
            });

            await this.dbContext.SaveChangesAsync();

            return ServiceResult.Success();
        }
    }
}
