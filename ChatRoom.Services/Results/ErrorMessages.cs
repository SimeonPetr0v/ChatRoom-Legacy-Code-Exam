namespace ChatRoom.Services.Results
{
    public static class ErrorMessages
    {
        public const string RoomNotFound = "The chat room does not exist.";
        public const string UserNotFound = "The user does not exist.";
        public const string NotRoomOwner = "Only the owner of the chat room can do this.";
        public const string NotRoomMember = "Only members of the chat room can do this.";
        public const string AlreadyMember = "The user is already a member of the chat room.";
        public const string NotMember = "The user is not a member of the chat room.";
        public const string CannotRemoveOwner = "The owner cannot be removed from their own chat room.";
    }
}
