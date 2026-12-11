using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;
using ChatRoom.Services.Results;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<ServiceResult<ChatRoomViewModel>> GetChatDetailsAsync(int roomId, string userId)
        {
            var room = await this.dbContext.ChatRooms
                .AsNoTracking()
                .Where(r => r.Id == roomId)
                .Select(r => new
                {
                    r.Id,
                    r.Name,
                    r.OwnerId,
                    IsMember = r.Members.Any(m => m.ChatUserId == userId),
                })
                .FirstOrDefaultAsync();

            if (room is null)
            {
                return ServiceResult<ChatRoomViewModel>.NotFound(ErrorMessages.RoomNotFound);
            }

            if (!room.IsMember)
            {
                return ServiceResult<ChatRoomViewModel>.Forbidden(ErrorMessages.NotRoomMember);
            }

            List<MessageViewModel> messages = await this.dbContext.Messages
                .AsNoTracking()
                .Where(m => m.ChatRoomId == roomId)
                .OrderBy(m => m.Id)
                .Select(m => new MessageViewModel
                {
                    Content = m.Content,
                    Owner = m.Owner.UserName!,
                })
                .ToListAsync();

            List<string> members = await this.dbContext.ChatRoomsUsers
                .AsNoTracking()
                .Where(m => m.ChatRoomId == roomId)
                .Select(m => m.ChatUser.UserName!)
                .OrderBy(name => name)
                .ToListAsync();

            return ServiceResult<ChatRoomViewModel>.Success(new ChatRoomViewModel
            {
                Id = room.Id,
                Name = room.Name,
                OwnerId = room.OwnerId,
                Messages = messages,
                Members = members,
            });
        }

        public async Task<ServiceResult<ChatRoomModel>> GetOwnedChatRoomAsync(int roomId, string userId)
        {
            ChatRoomModel? room = await this.dbContext.ChatRooms
                .AsNoTracking()
                .Where(r => r.Id == roomId)
                .Select(r => new ChatRoomModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    OwnerId = r.OwnerId,
                    Owner = r.Owner.UserName!,
                })
                .FirstOrDefaultAsync();

            if (room is null)
            {
                return ServiceResult<ChatRoomModel>.NotFound(ErrorMessages.RoomNotFound);
            }

            if (room.OwnerId != userId)
            {
                return ServiceResult<ChatRoomModel>.Forbidden(ErrorMessages.NotRoomOwner);
            }

            return ServiceResult<ChatRoomModel>.Success(room);
        }

        public async Task<int> SaveChatRoomAsync(string name, string ownerId)
        {
            var room = new Data.ChatRoom
            {
                Name = name,
                OwnerId = ownerId,
            };

            room.Members.Add(new ChatRoomUser { ChatUserId = ownerId });

            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            return room.Id;
        }

        public async Task<ServiceResult> EditChatRoomAsync(int roomId, string name, string userId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms.FindAsync(roomId);

            ServiceResult? error = RoomGuard.EnsureOwner(room, userId);
            if (error is not null)
            {
                return error;
            }

            room!.Name = name;
            await this.dbContext.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeleteChatRoomAsync(int roomId, string userId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms
                .Include(r => r.Members)
                .Include(r => r.Messages)
                .FirstOrDefaultAsync(r => r.Id == roomId);

            ServiceResult? error = RoomGuard.EnsureOwner(room, userId);
            if (error is not null)
            {
                return error;
            }

            this.dbContext.ChatRooms.Remove(room!);
            await this.dbContext.SaveChangesAsync();

            return ServiceResult.Success();
        }
    }
}
