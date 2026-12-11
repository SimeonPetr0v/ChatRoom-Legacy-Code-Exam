using Microsoft.AspNetCore.Identity;

namespace ChatRoom.Data
{
    public class ChatUser : IdentityUser
    {
        public ICollection<ChatRoom> IsOwnerOf { get; set; } = new HashSet<ChatRoom>();

        public ICollection<ChatRoomUser> IsMemberOf { get; set; } = new HashSet<ChatRoomUser>();

        public ICollection<Message> Messages { get; set; } = new HashSet<Message>();
    }
}
