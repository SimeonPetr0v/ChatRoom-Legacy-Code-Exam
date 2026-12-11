namespace ChatRoom.Data
{
    public class ChatRoomUser
    {
        public int ChatRoomId { get; set; }

        public ChatRoom ChatRoom { get; set; } = null!;

        public string ChatUserId { get; set; } = null!;

        public ChatUser ChatUser { get; set; } = null!;
    }
}
