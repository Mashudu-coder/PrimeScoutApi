namespace PrimeScoutApi.Models.Dtos.MessageDtos
{
    public class ConversationDto
    {
        public int OtherUserId { get; set; }
        public string? OtherUserName { get; set; }
        public string? LastMessageText { get; set; }
        public DateTime? LastMessageDate { get; set; }
        public bool LastMessageFromMe { get; set; }
        public int UnreadCount { get; set; }
    }
}
