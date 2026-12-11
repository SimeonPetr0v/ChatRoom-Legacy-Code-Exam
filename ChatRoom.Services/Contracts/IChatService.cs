using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Results;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        Task<ServiceResult<ChatRoomViewModel>> GetChatDetailsAsync(int roomId, string userId);

        Task<ServiceResult<ChatRoomModel>> GetOwnedChatRoomAsync(int roomId, string userId);

        Task<int> SaveChatRoomAsync(string name, string ownerId);

        Task<ServiceResult> EditChatRoomAsync(int roomId, string name, string userId);

        Task<ServiceResult> DeleteChatRoomAsync(int roomId, string userId);
    }
}
