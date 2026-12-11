using ChatRoom.Data;
using ChatRoom.Tests.Common;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    public abstract class UnitTestsBase
    {
        protected TestDb testDb = null!;
        protected ApplicationDbContext dbContext = null!;

        [SetUp]
        public void SetUpBase()
        {
            this.testDb = new TestDb();
            this.dbContext = this.testDb.CreateDbContext();
        }

        [TearDown]
        public void TearDownBase()
        {
            this.dbContext.Dispose();
        }

        protected ApplicationDbContext CreateVerificationContext()
            => this.testDb.CreateDbContext();
    }
}
