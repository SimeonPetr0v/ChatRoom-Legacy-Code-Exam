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
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService = null!;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            ServiceResult<UserFormModel> result = await this.userService
                .GetUsersToAddAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUser.Id);

            Assert.That(result.Succeeded, Is.True);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Value!.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
                Assert.That(result.Value.RoomName, Is.EqualTo(this.testDb.LondonChatRoom.Name));
                Assert.That(result.Value.Users.Select(u => u.Id), Is.EqualTo(new[] { this.testDb.UserMaria.Id }));
                Assert.That(result.Value.Users.Select(u => u.UserName), Is.EqualTo(new[] { "maria" }));
            }
        }

        [Test]
        public async Task Test_GetUsersToAdd_ByNonOwner_ReturnsForbidden()
        {
            ServiceResult<UserFormModel> result = await this.userService
                .GetUsersToAddAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
            Assert.That(result.Value, Is.Null);
        }

        [Test]
        public async Task Test_GetUsersToAdd_ForMissingRoom_ReturnsNotFound()
        {
            ServiceResult<UserFormModel> result = await this.userService.GetUsersToAddAsync(999, this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        }

        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            string mariaId = this.testDb.UserMaria.Id;

            ServiceResult result = await this.userService.AddUserToRoomAsync(roomId, mariaId, this.testDb.GuestUser.Id);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            List<string> members = await verifyDb.ChatRoomsUsers
                .Where(m => m.ChatRoomId == roomId)
                .Select(m => m.ChatUserId)
                .ToListAsync();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Succeeded, Is.True);
                Assert.That(members, Has.Count.EqualTo(3));
                Assert.That(members, Does.Contain(mariaId));
            }
        }

        [Test]
        public async Task Test_AddUserToRoom_AddedUserNoLongerOfferedForAdding()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            string ownerId = this.testDb.GuestUser.Id;
            await this.userService.AddUserToRoomAsync(roomId, this.testDb.UserMaria.Id, ownerId);

            ServiceResult<UserFormModel> toAdd = await this.userService.GetUsersToAddAsync(roomId, ownerId);
            ServiceResult<UserFormModel> toRemove = await this.userService.GetUsersToRemoveAsync(roomId, ownerId);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(toAdd.Value!.Users, Is.Empty);
                Assert.That(toRemove.Value!.Users.Select(u => u.UserName), Does.Contain("maria"));
            }
        }

        [Test]
        public async Task Test_AddUserToRoom_WhenAlreadyMember_ReturnsInvalidWithoutDuplicate()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            string memberId = this.testDb.GuestUserTwo.Id;

            ServiceResult result = await this.userService.AddUserToRoomAsync(roomId, memberId, this.testDb.GuestUser.Id);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Invalid));
                Assert.That(result.Error, Is.EqualTo(ErrorMessages.AlreadyMember));
                Assert.That(await verifyDb.ChatRoomsUsers.CountAsync(m => m.ChatRoomId == roomId && m.ChatUserId == memberId), Is.EqualTo(1));
            }
        }

        [Test]
        public async Task Test_AddUserToRoom_Twice_AddsOnlyOneMembership()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            string mariaId = this.testDb.UserMaria.Id;
            string ownerId = this.testDb.GuestUser.Id;

            ServiceResult first = await this.userService.AddUserToRoomAsync(roomId, mariaId, ownerId);
            ServiceResult second = await this.userService.AddUserToRoomAsync(roomId, mariaId, ownerId);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(first.Succeeded, Is.True);
                Assert.That(second.Status, Is.EqualTo(ServiceResultStatus.Invalid));
                Assert.That(await verifyDb.ChatRoomsUsers.CountAsync(m => m.ChatRoomId == roomId && m.ChatUserId == mariaId), Is.EqualTo(1));
            }
        }

        [Test]
        public async Task Test_AddUserToRoom_WithMissingUser_ReturnsInvalid()
        {
            int membershipsBefore = await this.dbContext.ChatRoomsUsers.CountAsync();

            ServiceResult result = await this.userService
                .AddUserToRoomAsync(this.testDb.LondonChatRoom.Id, "no-such-user", this.testDb.GuestUser.Id);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Invalid));
                Assert.That(result.Error, Is.EqualTo(ErrorMessages.UserNotFound));
                Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(), Is.EqualTo(membershipsBefore));
            }
        }

        [Test]
        public async Task Test_AddUserToRoom_WithMissingRoom_ReturnsNotFound()
        {
            int membershipsBefore = await this.dbContext.ChatRoomsUsers.CountAsync();

            ServiceResult result = await this.userService
                .AddUserToRoomAsync(999, this.testDb.UserMaria.Id, this.testDb.GuestUser.Id);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.NotFound));
                Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(), Is.EqualTo(membershipsBefore));
            }
        }

        [Test]
        public async Task Test_AddUserToRoom_ByNonOwner_ReturnsForbiddenAndAddsNothing()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            ServiceResult result = await this.userService
                .AddUserToRoomAsync(roomId, this.testDb.UserMaria.Id, this.testDb.GuestUserTwo.Id);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
                Assert.That(await verifyDb.ChatRoomsUsers.AnyAsync(m => m.ChatRoomId == roomId && m.ChatUserId == this.testDb.UserMaria.Id), Is.False);
            }
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
        {
            ServiceResult<UserFormModel> result = await this.userService
                .GetUsersToRemoveAsync(this.testDb.UniChatRoom.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(result.Succeeded, Is.True);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Value!.Id, Is.EqualTo(this.testDb.UniChatRoom.Id));
                Assert.That(result.Value.RoomName, Is.EqualTo(this.testDb.UniChatRoom.Name));
                Assert.That(result.Value.Users.Select(u => u.Id), Is.EqualTo(new[] { this.testDb.GuestUser.Id }));
            }
        }

        [Test]
        public async Task Test_GetUsersToRemove_ByNonOwner_ReturnsForbidden()
        {
            ServiceResult<UserFormModel> result = await this.userService
                .GetUsersToRemoveAsync(this.testDb.UniChatRoom.Id, this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            string removedId = this.testDb.GuestUserTwo.Id;

            ServiceResult result = await this.userService.RemoveUserFromRoomAsync(roomId, removedId, this.testDb.GuestUser.Id);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            List<string> members = await verifyDb.ChatRoomsUsers
                .Where(m => m.ChatRoomId == roomId)
                .Select(m => m.ChatUserId)
                .ToListAsync();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Succeeded, Is.True);
                Assert.That(members, Is.EqualTo(new[] { this.testDb.GuestUser.Id }));
                Assert.That(await verifyDb.ChatRoomsUsers.AnyAsync(m => m.ChatRoomId == this.testDb.UniChatRoom.Id && m.ChatUserId == removedId), Is.True);
            }
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovedUserLosesAccessToRoom()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            string removedId = this.testDb.GuestUserTwo.Id;
            await this.userService.RemoveUserFromRoomAsync(roomId, removedId, this.testDb.GuestUser.Id);

            ServiceResult<ChatRoomViewModel> details = await new ChatService(this.dbContext).GetChatDetailsAsync(roomId, removedId);

            Assert.That(details.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_WhenUserIsNotMember_ReturnsInvalid()
        {
            int membershipsBefore = await this.dbContext.ChatRoomsUsers.CountAsync();

            ServiceResult result = await this.userService
                .RemoveUserFromRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id, this.testDb.GuestUser.Id);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Invalid));
                Assert.That(result.Error, Is.EqualTo(ErrorMessages.NotMember));
                Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(), Is.EqualTo(membershipsBefore));
            }
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_Owner_ReturnsInvalidAndKeepsOwner()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            string ownerId = this.testDb.GuestUser.Id;

            ServiceResult result = await this.userService.RemoveUserFromRoomAsync(roomId, ownerId, ownerId);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Invalid));
                Assert.That(result.Error, Is.EqualTo(ErrorMessages.CannotRemoveOwner));
                Assert.That(await verifyDb.ChatRoomsUsers.AnyAsync(m => m.ChatRoomId == roomId && m.ChatUserId == ownerId), Is.True);
            }
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_WithMissingRoom_ReturnsNotFound()
        {
            ServiceResult result = await this.userService
                .RemoveUserFromRoomAsync(999, this.testDb.GuestUserTwo.Id, this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_ByNonOwner_ReturnsForbiddenAndKeepsMembership()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            string ownerId = this.testDb.GuestUser.Id;

            ServiceResult result = await this.userService
                .RemoveUserFromRoomAsync(roomId, ownerId, this.testDb.GuestUserTwo.Id);

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
                Assert.That(await verifyDb.ChatRoomsUsers.CountAsync(m => m.ChatRoomId == roomId), Is.EqualTo(2));
            }
        }
    }
}
