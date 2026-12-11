using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Data
{
    public static class ChatRoomSeed
    {
        public const string GuestUserId = "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e";
        public const string GuestTwoUserId = "dea12856-c198-4129-b3f3-b893d8395082";
        public const string MariaUserId = "b2c9d1a4-3c1f-4b6e-9a57-0f6e5a1c2d3e";

        public const int LondonChatRoomId = 1;
        public const int UniChatRoomId = 2;

        public static void SeedDatabase(ModelBuilder builder)
        {
            var hasher = new PasswordHasher<ChatUser>();

            builder.Entity<ChatUser>().HasData(
                CreateUser(hasher, GuestUserId, "guest", "guest@mail.com"),
                CreateUser(hasher, GuestTwoUserId, "guest2", "guest2@mail.com"),
                CreateUser(hasher, MariaUserId, "maria", "maria@mail.com"));

            builder.Entity<ChatRoom>().HasData(
                new ChatRoom { Id = LondonChatRoomId, Name = "Our Journey to London", OwnerId = GuestUserId },
                new ChatRoom { Id = UniChatRoomId, Name = "Informatics University Group", OwnerId = GuestTwoUserId });

            builder.Entity<Message>().HasData(
                new Message { Id = 1, Content = "Hello Guest Two", OwnerId = GuestUserId, ChatRoomId = LondonChatRoomId },
                new Message { Id = 2, Content = "Hello Guest!", OwnerId = GuestTwoUserId, ChatRoomId = LondonChatRoomId },
                new Message { Id = 3, Content = "We need to finish building this app!", OwnerId = GuestUserId, ChatRoomId = UniChatRoomId });

            builder.Entity<ChatRoomUser>().HasData(
                new ChatRoomUser { ChatRoomId = LondonChatRoomId, ChatUserId = GuestUserId },
                new ChatRoomUser { ChatRoomId = LondonChatRoomId, ChatUserId = GuestTwoUserId },
                new ChatRoomUser { ChatRoomId = UniChatRoomId, ChatUserId = GuestUserId },
                new ChatRoomUser { ChatRoomId = UniChatRoomId, ChatUserId = GuestTwoUserId });
        }

        private static ChatUser CreateUser(IPasswordHasher<ChatUser> hasher, string id, string userName, string email)
        {
            var user = new ChatUser
            {
                Id = id,
                UserName = userName,
                NormalizedUserName = userName.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
                SecurityStamp = id,
                ConcurrencyStamp = id,
            };

            user.PasswordHash = hasher.HashPassword(user, userName);

            return user;
        }
    }
}
