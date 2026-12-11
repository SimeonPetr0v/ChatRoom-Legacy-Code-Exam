using ChatRoom.Services.Results;
using ChatRoom.WebApp.Claims;

using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    public abstract class BaseController : Controller
    {
        protected const string ErrorKey = "Error";

        protected string CurrentUserId => this.User.Id();

        protected IActionResult Failure(ServiceResult result)
            => result.Status switch
            {
                ServiceResultStatus.NotFound => this.NotFound(),
                ServiceResultStatus.Forbidden => this.Unauthorized(),
                _ => throw new InvalidOperationException($"Unexpected service result status '{result.Status}'."),
            };
    }
}
