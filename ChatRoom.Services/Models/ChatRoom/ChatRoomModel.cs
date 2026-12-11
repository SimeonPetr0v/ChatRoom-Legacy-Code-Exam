namespace ChatRoom.Services.Models.ChatRoom
{
    public class ChatRoomModel
    {
        public int Id { get; init; }

        public string Name { get; init; } = null!;

        public string OwnerId { get; init; } = null!;

        public string Owner { get; init; } = null!;
    }
}
