using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext dbContext;

        public HomeService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<HomeViewModel> GetUserRoomsAsync(string userId)
        {
            List<ChatRoomModel> rooms = await this.dbContext.ChatRoomsUsers
                .AsNoTracking()
                .Where(m => m.ChatUserId == userId)
                .Select(m => m.ChatRoom)
                .OrderBy(r => r.Name)
                .Select(r => new ChatRoomModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    OwnerId = r.OwnerId,
                    Owner = r.Owner.UserName!,
                })
                .ToListAsync();

            return new HomeViewModel { ChatRooms = rooms };
        }
    }
}
