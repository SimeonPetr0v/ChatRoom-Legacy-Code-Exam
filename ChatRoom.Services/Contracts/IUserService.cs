using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Results;

namespace ChatRoom.Services.Contracts
{
    public interface IUserService
    {
        Task<ServiceResult<UserFormModel>> GetUsersToAddAsync(int roomId, string requesterId);

        Task<ServiceResult> AddUserToRoomAsync(int roomId, string userId, string requesterId);

        Task<ServiceResult<UserFormModel>> GetUsersToRemoveAsync(int roomId, string requesterId);

        Task<ServiceResult> RemoveUserFromRoomAsync(int roomId, string userId, string requesterId);
    }
}
