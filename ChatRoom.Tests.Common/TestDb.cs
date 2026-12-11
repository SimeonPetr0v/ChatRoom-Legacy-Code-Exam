using ChatRoom.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Tests.Common
{
    public class TestDb
    {
        private readonly string uniqueDbName = $"ChatRoom-TestDb-{Guid.NewGuid()}";

        public TestDb()
        {
            this.GuestUser = CreateUser("guest");
            this.GuestUserTwo = CreateUser("guestTwo");
            this.UserMaria = CreateUser("maria");

            this.LondonChatRoom = new Data.ChatRoom
            {
                Id = 1,
                Name = "Our Journey to London",
                OwnerId = this.GuestUser.Id,
            };

            this.UniChatRoom = new Data.ChatRoom
            {
                Id = 2,
                Name = "Informatics University Group",
                OwnerId = this.GuestUserTwo.Id,
            };

            this.SeedDatabase();
        }

        public ChatUser GuestUser { get; }

        public ChatUser GuestUserTwo { get; }

        public ChatUser UserMaria { get; }

        public Data.ChatRoom LondonChatRoom { get; }

        public Data.ChatRoom UniChatRoom { get; }

        public ApplicationDbContext CreateDbContext()
        {
            DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(this.uniqueDbName)
                .Options;

            return new ApplicationDbContext(options, seedDb: false);
        }

        private static ChatUser CreateUser(string userName)
        {
            var user = new ChatUser
            {
                UserName = userName,
                NormalizedUserName = userName.ToUpperInvariant(),
                Email = $"{userName}@mail.com",
                NormalizedEmail = $"{userName}@mail.com".ToUpperInvariant(),
                SecurityStamp = Guid.NewGuid().ToString(),
            };

            user.PasswordHash = new PasswordHasher<ChatUser>().HashPassword(user, userName);

            return user;
        }

        private void SeedDatabase()
        {
            using ApplicationDbContext dbContext = this.CreateDbContext();

            dbContext.Users.AddRange(this.GuestUser, this.GuestUserTwo, this.UserMaria);
            dbContext.ChatRooms.AddRange(this.LondonChatRoom, this.UniChatRoom);

            dbContext.ChatRoomsUsers.AddRange(
                new ChatRoomUser { ChatRoomId = this.LondonChatRoom.Id, ChatUserId = this.GuestUser.Id },
                new ChatRoomUser { ChatRoomId = this.LondonChatRoom.Id, ChatUserId = this.GuestUserTwo.Id },
                new ChatRoomUser { ChatRoomId = this.UniChatRoom.Id, ChatUserId = this.GuestUser.Id },
                new ChatRoomUser { ChatRoomId = this.UniChatRoom.Id, ChatUserId = this.GuestUserTwo.Id });

            dbContext.Messages.AddRange(
                new Message { Id = 1, Content = "Hello Guest Two", ChatRoomId = this.LondonChatRoom.Id, OwnerId = this.GuestUser.Id },
                new Message { Id = 2, Content = "Hello Guest!", ChatRoomId = this.LondonChatRoom.Id, OwnerId = this.GuestUserTwo.Id });

            dbContext.SaveChanges();
        }
    }
}
