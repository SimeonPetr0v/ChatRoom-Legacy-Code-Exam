using System.ComponentModel.DataAnnotations;

namespace ChatRoom.Data
{
    using static DataConstants;

    public class Message
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(MaxMessageContent)]
        public string Content { get; set; } = null!;

        public int ChatRoomId { get; set; }

        public ChatRoom ChatRoom { get; set; } = null!;

        [Required]
        public string OwnerId { get; set; } = null!;

        public ChatUser Owner { get; set; } = null!;
    }
}
