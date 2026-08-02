using FitnessTrainer.Models.Enums;

namespace FitnessTrainer.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int SenderId { get; set; }

        public UserRole SenderRole { get; set; }

        public int ReceiverId { get; set; }

        public UserRole ReceiverRole { get; set; }

        public string MessageText { get; set; }

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }
    }
}
