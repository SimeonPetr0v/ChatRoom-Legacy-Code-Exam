using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Results;
using ChatRoom.WebApp.Models.ChatRoom;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : BaseController
    {
        private readonly IChatService chatService;
        private readonly IUserService userService;

        public ChatRoomController(IChatService chatService, IUserService userService)
        {
            this.chatService = chatService;
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            ServiceResult<ChatRoomViewModel> result = await this.chatService.GetChatDetailsAsync(id, this.CurrentUserId);

            return result.Succeeded ? this.View(result.Value) : this.Failure(result);
        }

        [HttpGet]
        public IActionResult Create()
            => this.View(new ChatRoomFormModel());

        [HttpPost]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.chatService.SaveChatRoomAsync(model.Name, this.CurrentUserId);

            return this.RedirectToHome();
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ServiceResult<ChatRoomModel> result = await this.chatService.GetOwnedChatRoomAsync(id, this.CurrentUserId);

            return result.Succeeded ? this.View(result.Value) : this.Failure(result);
        }

        [HttpPost]
        [ActionName(nameof(Delete))]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            ServiceResult result = await this.chatService.DeleteChatRoomAsync(id, this.CurrentUserId);

            return result.Succeeded ? this.RedirectToHome() : this.Failure(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ServiceResult<ChatRoomModel> result = await this.chatService.GetOwnedChatRoomAsync(id, this.CurrentUserId);
            if (!result.Succeeded)
            {
                return this.Failure(result);
            }

            return this.View(new ChatRoomFormModel { Name = result.Value!.Name });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                ServiceResult<ChatRoomModel> access = await this.chatService.GetOwnedChatRoomAsync(id, this.CurrentUserId);

                return access.Succeeded ? this.View(model) : this.Failure(access);
            }

            ServiceResult result = await this.chatService.EditChatRoomAsync(id, model.Name, this.CurrentUserId);

            return result.Succeeded ? this.RedirectToHome() : this.Failure(result);
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            ServiceResult<UserFormModel> result = await this.userService.GetUsersToAddAsync(chatRoomId, this.CurrentUserId);

            return result.Succeeded ? this.View(result.Value) : this.Failure(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(int chatRoomId, string userId)
        {
            ServiceResult result = await this.userService.AddUserToRoomAsync(chatRoomId, userId, this.CurrentUserId);

            return this.MembershipChanged(result, chatRoomId, nameof(this.AddUser));
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            ServiceResult<UserFormModel> result = await this.userService.GetUsersToRemoveAsync(chatRoomId, this.CurrentUserId);

            return result.Succeeded ? this.View(result.Value) : this.Failure(result);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser(int chatRoomId, string userId)
        {
            ServiceResult result = await this.userService.RemoveUserFromRoomAsync(chatRoomId, userId, this.CurrentUserId);

            return this.MembershipChanged(result, chatRoomId, nameof(this.RemoveUser));
        }

        private IActionResult MembershipChanged(ServiceResult result, int chatRoomId, string formAction)
        {
            if (result.Succeeded)
            {
                return this.RedirectToAction(nameof(this.Details), new { id = chatRoomId });
            }

            if (result.Status == ServiceResultStatus.Invalid)
            {
                this.TempData[ErrorKey] = result.Error;

                return this.RedirectToAction(formAction, new { chatRoomId });
            }

            return this.Failure(result);
        }

        private IActionResult RedirectToHome()
            => this.RedirectToAction(nameof(HomeController.Index), "Home");
    }
}
