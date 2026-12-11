using ChatRoom.Services.Results;

namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        Task<ServiceResult> SaveMessageAsync(int roomId, string userId, string content);
    }
}
