namespace PrimeScoutApi.Models.Dtos.MessageDtos
{
    public class MessageDto
    {
        public int MessageId { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string MessageText { get; set; } = null!;
        public DateTime DateSent { get; set; }
        public bool IsRead { get; set; }
    }
}
