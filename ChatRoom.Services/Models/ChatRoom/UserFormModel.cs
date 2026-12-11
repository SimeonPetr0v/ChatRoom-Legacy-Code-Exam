using ChatRoom.Services.Models.User;

namespace ChatRoom.Services.Models.ChatRoom
{
    public class UserFormModel
    {
        public int Id { get; init; }

        public string RoomName { get; init; } = null!;

        public IReadOnlyList<UserModel> Users { get; init; } = [];
    }
}
