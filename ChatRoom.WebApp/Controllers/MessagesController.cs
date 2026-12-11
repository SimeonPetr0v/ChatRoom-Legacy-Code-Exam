using ChatRoom.Services.Contracts;
using ChatRoom.Services.Results;
using ChatRoom.WebApp.Models.Message;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class MessagesController : BaseController
    {
        private readonly IMessageService messageService;

        public MessagesController(IMessageService messageService)
        {
            this.messageService = messageService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(int chatRoomId, MessageFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                this.TempData[ErrorKey] = this.ModelState.Values
                    .SelectMany(entry => entry.Errors)
                    .Select(error => error.ErrorMessage)
                    .FirstOrDefault();

                return this.RedirectToDetails(chatRoomId);
            }

            ServiceResult result = await this.messageService.SaveMessageAsync(chatRoomId, this.CurrentUserId, model.NewMessage);
            if (!result.Succeeded)
            {
                return this.Failure(result);
            }

            return this.RedirectToDetails(chatRoomId);
        }

        private IActionResult RedirectToDetails(int chatRoomId)
            => this.RedirectToAction(nameof(ChatRoomController.Details), "ChatRoom", new { id = chatRoomId });
    }
}
