using ChatRoom.Services.Results;

namespace ChatRoom.Services
{
    internal static class RoomGuard
    {
        public static ServiceResult? EnsureOwner(Data.ChatRoom? room, string userId)
        {
            if (room is null)
            {
                return ServiceResult.NotFound(ErrorMessages.RoomNotFound);
            }

            if (room.OwnerId != userId)
            {
                return ServiceResult.Forbidden(ErrorMessages.NotRoomOwner);
            }

            return null;
        }
    }
}
