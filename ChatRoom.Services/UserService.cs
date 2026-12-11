using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.User;
using ChatRoom.Services.Results;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<ServiceResult<UserFormModel>> GetUsersToAddAsync(int roomId, string requesterId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == roomId);

            ServiceResult? error = RoomGuard.EnsureOwner(room, requesterId);
            if (error is not null)
            {
                return ServiceResult<UserFormModel>.Failure(error);
            }

            List<UserModel> users = await this.dbContext.Users
                .AsNoTracking()
                .Where(u => !u.IsMemberOf.Any(m => m.ChatRoomId == roomId))
                .OrderBy(u => u.UserName)
                .Select(u => new UserModel { Id = u.Id, UserName = u.UserName! })
                .ToListAsync();

            return ServiceResult<UserFormModel>.Success(new UserFormModel
            {
                Id = room!.Id,
                RoomName = room.Name,
                Users = users,
            });
        }

        public async Task<ServiceResult> AddUserToRoomAsync(int roomId, string userId, string requesterId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms.FindAsync(roomId);

            ServiceResult? error = RoomGuard.EnsureOwner(room, requesterId);
            if (error is not null)
            {
                return error;
            }

            if (!await this.dbContext.Users.AnyAsync(u => u.Id == userId))
            {
                return ServiceResult.Invalid(ErrorMessages.UserNotFound);
            }

            if (await this.IsMemberAsync(roomId, userId))
            {
                return ServiceResult.Invalid(ErrorMessages.AlreadyMember);
            }

            this.dbContext.ChatRoomsUsers.Add(new ChatRoomUser
            {
                ChatRoomId = roomId,
                ChatUserId = userId,
            });

            await this.dbContext.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult<UserFormModel>> GetUsersToRemoveAsync(int roomId, string requesterId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == roomId);

            ServiceResult? error = RoomGuard.EnsureOwner(room, requesterId);
            if (error is not null)
            {
                return ServiceResult<UserFormModel>.Failure(error);
            }

            string ownerId = room!.OwnerId;

            List<UserModel> users = await this.dbContext.ChatRoomsUsers
                .AsNoTracking()
                .Where(m => m.ChatRoomId == roomId && m.ChatUserId != ownerId)
                .Select(m => m.ChatUser)
                .OrderBy(u => u.UserName)
                .Select(u => new UserModel { Id = u.Id, UserName = u.UserName! })
                .ToListAsync();

            return ServiceResult<UserFormModel>.Success(new UserFormModel
            {
                Id = room!.Id,
                RoomName = room.Name,
                Users = users,
            });
        }

        public async Task<ServiceResult> RemoveUserFromRoomAsync(int roomId, string userId, string requesterId)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms.FindAsync(roomId);

            ServiceResult? error = RoomGuard.EnsureOwner(room, requesterId);
            if (error is not null)
            {
                return error;
            }

            if (room!.OwnerId == userId)
            {
                return ServiceResult.Invalid(ErrorMessages.CannotRemoveOwner);
            }

            ChatRoomUser? membership = await this.dbContext.ChatRoomsUsers
                .FirstOrDefaultAsync(m => m.ChatRoomId == roomId && m.ChatUserId == userId);

            if (membership is null)
            {
                return ServiceResult.Invalid(ErrorMessages.NotMember);
            }

            this.dbContext.ChatRoomsUsers.Remove(membership);
            await this.dbContext.SaveChangesAsync();

            return ServiceResult.Success();
        }

        private Task<bool> IsMemberAsync(int roomId, string userId)
            => this.dbContext.ChatRoomsUsers.AnyAsync(m => m.ChatRoomId == roomId && m.ChatUserId == userId);
    }
}
