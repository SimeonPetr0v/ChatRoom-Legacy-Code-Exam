using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Results;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService = null!;

        [SetUp]
        public void SetUp()
        {
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            Data.ChatRoom room = this.testDb.LondonChatRoom;

            ServiceResult<ChatRoomViewModel> result =
                await this.chatService.GetChatDetailsAsync(room.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(result.Succeeded, Is.True);
            ChatRoomViewModel details = result.Value!;
            using (Assert.EnterMultipleScope())
            {
                Assert.That(details.Id, Is.EqualTo(room.Id));
                Assert.That(details.Name, Is.EqualTo(room.Name));
                Assert.That(details.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
                Assert.That(details.Messages.Select(m => m.Content), Is.EqualTo(new[] { "Hello Guest Two", "Hello Guest!" }));
                Assert.That(details.Messages.Select(m => m.Owner), Is.EqualTo(new[] { "guest", "guestTwo" }));
                Assert.That(details.Members, Is.EqualTo(new[] { "guest", "guestTwo" }));
            }
        }

        [Test]
        public async Task Test_GetChatDetails_ForMissingRoom_ReturnsNotFound()
        {
            ServiceResult<ChatRoomViewModel> result =
                await this.chatService.GetChatDetailsAsync(999, this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.NotFound));
            Assert.That(result.Value, Is.Null);
        }

        [Test]
        public async Task Test_GetChatDetails_ForNonMember_ReturnsForbidden()
        {
            ServiceResult<ChatRoomViewModel> result =
                await this.chatService.GetChatDetailsAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
            Assert.That(result.Value, Is.Null);
        }

        [Test]
        public async Task Test_GetOwnedChatRoom_ForOwner_ReturnsRoom()
        {
            ServiceResult<ChatRoomModel> result =
                await this.chatService.GetOwnedChatRoomAsync(this.testDb.UniChatRoom.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(result.Succeeded, Is.True);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Value!.Id, Is.EqualTo(this.testDb.UniChatRoom.Id));
                Assert.That(result.Value.Name, Is.EqualTo(this.testDb.UniChatRoom.Name));
                Assert.That(result.Value.OwnerId, Is.EqualTo(this.testDb.GuestUserTwo.Id));
                Assert.That(result.Value.Owner, Is.EqualTo("guestTwo"));
            }
        }

        [Test]
        public async Task Test_GetOwnedChatRoom_ForMemberWhoIsNotOwner_ReturnsForbidden()
        {
            ServiceResult<ChatRoomModel> result =
                await this.chatService.GetOwnedChatRoomAsync(this.testDb.UniChatRoom.Id, this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
        }

        [Test]
        public async Task Test_GetOwnedChatRoom_ForMissingRoom_ReturnsNotFound()
        {
            ServiceResult<ChatRoomModel> result =
                await this.chatService.GetOwnedChatRoomAsync(999, this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        }

        [Test]
        public async Task Test_SaveChatRoom_AddsCorrectly()
        {
            string ownerId = this.testDb.UserMaria.Id;
            int roomsBefore = await this.dbContext.ChatRooms.CountAsync();

            int newRoomId = await this.chatService.SaveChatRoomAsync("Maria's Room", ownerId);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            Data.ChatRoom? saved = await verifyDb.ChatRooms
                .Include(r => r.Members)
                .FirstOrDefaultAsync(r => r.Id == newRoomId);

            Assert.That(saved, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(await verifyDb.ChatRooms.CountAsync(), Is.EqualTo(roomsBefore + 1));
                Assert.That(saved!.Name, Is.EqualTo("Maria's Room"));
                Assert.That(saved.OwnerId, Is.EqualTo(ownerId));
                Assert.That(saved.Members.Select(m => m.ChatUserId), Is.EqualTo(new[] { ownerId }));
            }
        }

        [Test]
        public async Task Test_SaveChatRoom_OwnerCanOpenTheNewRoom()
        {
            int newRoomId = await this.chatService.SaveChatRoomAsync("Fresh Room", this.testDb.UserMaria.Id);

            ServiceResult<ChatRoomViewModel> details =
                await this.chatService.GetChatDetailsAsync(newRoomId, this.testDb.UserMaria.Id);

            Assert.That(details.Succeeded, Is.True);
            Assert.That(details.Value!.Members, Is.EqualTo(new[] { "maria" }));
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesCorrectly()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            ServiceResult result = await this.chatService.DeleteChatRoomAsync(roomId, this.testDb.GuestUser.Id);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Succeeded, Is.True);
                Assert.That(await verifyDb.ChatRooms.AnyAsync(r => r.Id == roomId), Is.False);
                Assert.That(await verifyDb.ChatRoomsUsers.AnyAsync(m => m.ChatRoomId == roomId), Is.False);
                Assert.That(await verifyDb.Messages.AnyAsync(m => m.ChatRoomId == roomId), Is.False);
                Assert.That(await verifyDb.ChatRooms.AnyAsync(r => r.Id == this.testDb.UniChatRoom.Id), Is.True);
            }
        }

        [Test]
        public async Task Test_DeleteChatRoom_ByNonOwner_ReturnsForbiddenAndKeepsRoom()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            ServiceResult result = await this.chatService.DeleteChatRoomAsync(roomId, this.testDb.GuestUserTwo.Id);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
                Assert.That(await verifyDb.ChatRooms.AnyAsync(r => r.Id == roomId), Is.True);
                Assert.That(await verifyDb.Messages.CountAsync(m => m.ChatRoomId == roomId), Is.EqualTo(2));
            }
        }

        [Test]
        public async Task Test_DeleteChatRoom_ForMissingRoom_ReturnsNotFound()
        {
            int roomsBefore = await this.dbContext.ChatRooms.CountAsync();

            ServiceResult result = await this.chatService.DeleteChatRoomAsync(999, this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.NotFound));
            Assert.That(await this.dbContext.ChatRooms.CountAsync(), Is.EqualTo(roomsBefore));
        }

        [Test]
        public async Task Test_EditChatRoom_ChangesCorrectly()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            ServiceResult result = await this.chatService.EditChatRoomAsync(roomId, "Trip to Paris", this.testDb.GuestUser.Id);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            Data.ChatRoom edited = await verifyDb.ChatRooms.SingleAsync(r => r.Id == roomId);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Succeeded, Is.True);
                Assert.That(edited.Name, Is.EqualTo("Trip to Paris"));
                Assert.That(edited.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
            }
        }

        [Test]
        public async Task Test_EditChatRoom_ByNonOwner_ReturnsForbiddenAndKeepsName()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            ServiceResult result = await this.chatService.EditChatRoomAsync(roomId, "Hijacked", this.testDb.GuestUserTwo.Id);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
                Assert.That((await verifyDb.ChatRooms.SingleAsync(r => r.Id == roomId)).Name, Is.EqualTo("Our Journey to London"));
            }
        }

        [Test]
        public async Task Test_EditChatRoom_ForMissingRoom_ReturnsNotFound()
        {
            ServiceResult result = await this.chatService.EditChatRoomAsync(999, "Whatever", this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        }
    }
}
