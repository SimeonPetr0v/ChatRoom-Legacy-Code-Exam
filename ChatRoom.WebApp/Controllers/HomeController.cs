using ChatRoom.Services.Contracts;

using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IHomeService homeService;

        public HomeController(IHomeService homeService)
        {
            this.homeService = homeService;
        }

        public async Task<IActionResult> Index()
        {
            if (this.User.Identity?.IsAuthenticated != true)
            {
                return this.View();
            }

            return this.View(await this.homeService.GetUserRoomsAsync(this.CurrentUserId));
        }

        public IActionResult Error401()
            => this.View();

        public IActionResult Error404()
            => this.View();
    }
}
