using System.ComponentModel.DataAnnotations;

namespace ChatRoom.Data
{
    using static DataConstants;

    public class ChatRoom
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(MaxRoomName)]
        public string Name { get; set; } = null!;

        [Required]
        public string OwnerId { get; set; } = null!;

        public ChatUser Owner { get; set; } = null!;

        public ICollection<ChatRoomUser> Members { get; set; } = new HashSet<ChatRoomUser>();

        public ICollection<Message> Messages { get; set; } = new HashSet<Message>();
    }
}
