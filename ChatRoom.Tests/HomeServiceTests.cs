using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService = null!;

        [SetUp]
        public void SetUp()
        {
            this.homeService = new HomeService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            HomeViewModel model = await this.homeService.GetUserRoomsAsync(this.testDb.GuestUser.Id);

            Assert.That(model.ChatRooms, Has.Count.EqualTo(2));
            ChatRoomModel uni = model.ChatRooms[0];
            ChatRoomModel london = model.ChatRooms[1];
            using (Assert.EnterMultipleScope())
            {
                Assert.That(uni.Id, Is.EqualTo(this.testDb.UniChatRoom.Id));
                Assert.That(uni.Name, Is.EqualTo(this.testDb.UniChatRoom.Name));
                Assert.That(uni.OwnerId, Is.EqualTo(this.testDb.GuestUserTwo.Id));
                Assert.That(uni.Owner, Is.EqualTo("guestTwo"));
                Assert.That(london.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
                Assert.That(london.Owner, Is.EqualTo("guest"));
            }
        }

        [Test]
        public async Task Test_GetUserRooms_ForUserWithoutRooms_ReturnsEmptyList()
        {
            HomeViewModel model = await this.homeService.GetUserRoomsAsync(this.testDb.UserMaria.Id);

            Assert.That(model.ChatRooms, Is.Empty);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsOnlyRoomsTheUserIsMemberOf()
        {
            var userService = new UserService(this.dbContext);
            await userService.AddUserToRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id, this.testDb.GuestUser.Id);

            HomeViewModel model = await this.homeService.GetUserRoomsAsync(this.testDb.UserMaria.Id);

            Assert.That(model.ChatRooms.Select(r => r.Id), Is.EqualTo(new[] { this.testDb.LondonChatRoom.Id }));
        }
    }
}
