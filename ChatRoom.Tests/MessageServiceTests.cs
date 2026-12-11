using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Results;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService = null!;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            int roomId = this.testDb.UniChatRoom.Id;
            string userId = this.testDb.GuestUser.Id;

            ServiceResult result = await this.messageService.SaveMessageAsync(roomId, userId, "Exam is tomorrow!");

            using ApplicationDbContext verifyDb = this.CreateVerificationContext();
            List<Message> messages = await verifyDb.Messages.Where(m => m.ChatRoomId == roomId).ToListAsync();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Succeeded, Is.True);
                Assert.That(messages, Has.Count.EqualTo(1));
                Assert.That(messages[0].Content, Is.EqualTo("Exam is tomorrow!"));
                Assert.That(messages[0].OwnerId, Is.EqualTo(userId));
            }
        }

        [Test]
        public async Task Test_SaveComment_ByNonMember_ReturnsForbiddenAndSavesNothing()
        {
            int messagesBefore = await this.dbContext.Messages.CountAsync();

            ServiceResult result = await this.messageService
                .SaveMessageAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id, "Let me in");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.Forbidden));
                Assert.That(await this.dbContext.Messages.CountAsync(), Is.EqualTo(messagesBefore));
            }
        }

        [Test]
        public async Task Test_SaveComment_ToMissingRoom_ReturnsNotFoundAndSavesNothing()
        {
            int messagesBefore = await this.dbContext.Messages.CountAsync();

            ServiceResult result = await this.messageService.SaveMessageAsync(999, this.testDb.GuestUser.Id, "Anyone?");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Status, Is.EqualTo(ServiceResultStatus.NotFound));
                Assert.That(await this.dbContext.Messages.CountAsync(), Is.EqualTo(messagesBefore));
            }
        }
    }
}
