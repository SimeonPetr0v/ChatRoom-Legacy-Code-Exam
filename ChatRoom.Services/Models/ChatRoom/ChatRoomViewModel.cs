using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Models.ChatRoom
{
    public class ChatRoomViewModel
    {
        public int Id { get; init; }

        public string Name { get; init; } = null!;

        public string OwnerId { get; init; } = null!;

        public IReadOnlyList<MessageViewModel> Messages { get; init; } = [];

        public IReadOnlyList<string> Members { get; init; } = [];
    }
}
