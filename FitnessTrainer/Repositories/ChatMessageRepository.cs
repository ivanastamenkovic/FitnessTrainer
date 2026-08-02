using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using FitnessTrainer.Models.Enums;

namespace FitnessTrainer.Repositories
{
    public class ChatMessageRepository
    {
        private readonly string filePath = PathHelper.GetDataFile("chatMessages.json");

        private List<ChatMessage> messages;

        public ChatMessageRepository()
        {
            messages = JsonHelper.ReadFromFile<ChatMessage>(filePath) ?? new List<ChatMessage>();
        }

        public List<ChatMessage> GetAll() => messages;

        public void Add(ChatMessage message)
        {
            message.Id = GenerateId();
            messages.Add(message);
            Save();
        }

        public List<ChatMessage> GetConversation(int user1Id, UserRole user1Role, int user2Id, UserRole user2Role)
            => messages
                .Where(m =>
                    (m.SenderId == user1Id && m.SenderRole == user1Role &&
                     m.ReceiverId == user2Id && m.ReceiverRole == user2Role) ||
                    (m.SenderId == user2Id && m.SenderRole == user2Role &&
                     m.ReceiverId == user1Id && m.ReceiverRole == user1Role))
                .OrderBy(m => m.SentAt)
                .ToList();

        private void Save()
            => JsonHelper.WriteToFile(filePath, messages);

        private int GenerateId()
            => IdGenerator.GenerateId(messages, m => m.Id);
    }
}
