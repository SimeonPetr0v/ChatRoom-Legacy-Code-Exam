using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Data
{
    public class ApplicationDbContext : IdentityDbContext<ChatUser>
    {
        private readonly bool seedDb;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : this(options, seedDb: true)
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, bool seedDb)
            : base(options)
        {
            this.seedDb = seedDb;
        }

        public DbSet<ChatRoom> ChatRooms => this.Set<ChatRoom>();

        public DbSet<Message> Messages => this.Set<Message>();

        public DbSet<ChatRoomUser> ChatRoomsUsers => this.Set<ChatRoomUser>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ChatRoomUser>(entity =>
            {
                entity.HasKey(cu => new { cu.ChatRoomId, cu.ChatUserId });

                entity
                    .HasOne(cu => cu.ChatRoom)
                    .WithMany(r => r.Members)
                    .HasForeignKey(cu => cu.ChatRoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity
                    .HasOne(cu => cu.ChatUser)
                    .WithMany(u => u.IsMemberOf)
                    .HasForeignKey(cu => cu.ChatUserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder
                .Entity<ChatRoom>()
                .HasOne(r => r.Owner)
                .WithMany(u => u.IsOwnerOf)
                .HasForeignKey(r => r.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Message>(entity =>
            {
                entity
                    .HasOne(m => m.ChatRoom)
                    .WithMany(r => r.Messages)
                    .HasForeignKey(m => m.ChatRoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity
                    .HasOne(m => m.Owner)
                    .WithMany(u => u.Messages)
                    .HasForeignKey(m => m.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            if (this.seedDb)
            {
                ChatRoomSeed.SeedDatabase(builder);
            }
        }
    }
}
