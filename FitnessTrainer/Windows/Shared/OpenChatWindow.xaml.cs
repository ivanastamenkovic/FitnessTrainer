using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FitnessTrainer.Windows.Shared
{
    public class ChatPartner
    {
        public int UserId { get; set; }

        public UserRole Role { get; set; }

        public string DisplayName { get; set; }

        public bool CanSend { get; set; }
    }

    public class ChatMessageDisplay
    {
        public string MessageText { get; set; }

        public DateTime SentAt { get; set; }

        public string Alignment { get; set; }

        public string BubbleColor { get; set; }
    }

    public partial class OpenChatWindow : Window
    {
        private readonly ChatMessageRepository _chatRepository;
        private readonly ClientRequestRepository _requestRepository;
        private readonly ClientRepository _clientRepository;
        private readonly TrainerRepository _trainerRepository;

        private int _currentUserId;
        private UserRole _currentUserRole;

        private ChatPartner _selectedPartner;

        public OpenChatWindow()
        {
            InitializeComponent();

            _chatRepository = new ChatMessageRepository();
            _requestRepository = new ClientRequestRepository();
            _clientRepository = new ClientRepository();
            _trainerRepository = new TrainerRepository();

            var currentUser = CurrentUser.LoggedUser;

            List<ChatPartner> partners;

            if (currentUser is Models.Client client)
            {
                _currentUserId = client.Id;
                _currentUserRole = UserRole.Client;
                partners = GetPartnersForClient(client);
                PartnerListHeaderText.Text = "Trainers";
            }
            else if (currentUser is Models.Trainer trainer)
            {
                _currentUserId = trainer.Id;
                _currentUserRole = UserRole.Trainer;
                partners = GetPartnersForTrainer(trainer);
                PartnerListHeaderText.Text = "Clients";
            }
            else
            {
                partners = new List<ChatPartner>();
            }

            PartnersListBox.ItemsSource = partners;

            if (partners.Count == 0)
            {
                ChatHeaderText.Text = "No conversations yet.";
                MessageTextBox.IsEnabled = false;
                SendButton.IsEnabled = false;
            }
            else
            {
                PartnersListBox.SelectedIndex = 0;
            }
        }

        private List<ChatPartner> GetPartnersForClient(Models.Client client)
        {
            var requests = _requestRepository.GetByClientId(client.Id)
                .Where(r => r.Status == RequestStatus.Accepted || r.Status == RequestStatus.Completed);

            var trainers = _trainerRepository.GetAll();

            return requests
                .GroupBy(r => r.TrainerId)
                .Select(g =>
                {
                    var trainer = trainers.FirstOrDefault(t => t.Id == g.Key);

                    bool hasActive = g.Any(r => r.Status == RequestStatus.Accepted);

                    return new ChatPartner
                    {
                        UserId = g.Key,
                        Role = UserRole.Trainer,
                        DisplayName = trainer != null ? $"{trainer.Name} {trainer.Surname}" : "(unknown)",
                        CanSend = hasActive
                    };
                })
                .ToList();
        }

        private List<ChatPartner> GetPartnersForTrainer(Models.Trainer trainer)
        {
            var requests = _requestRepository.GetByTrainerId(trainer.Id)
                .Where(r => r.Status == RequestStatus.Accepted || r.Status == RequestStatus.Completed);

            var clients = _clientRepository.GetAll();

            return requests
                .GroupBy(r => r.ClientId)
                .Select(g =>
                {
                    var client = clients.FirstOrDefault(c => c.Id == g.Key);

                    bool hasActive = g.Any(r => r.Status == RequestStatus.Accepted);

                    return new ChatPartner
                    {
                        UserId = g.Key,
                        Role = UserRole.Client,
                        DisplayName = client != null ? $"{client.Name} {client.Surname}" : "(unknown)",
                        CanSend = hasActive
                    };
                })
                .ToList();
        }

        private void PartnersListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = PartnersListBox.SelectedItem as ChatPartner;

            if (selected == null)
                return;

            _selectedPartner = selected;

            ChatHeaderText.Text = selected.CanSend
                ? $"Chat with {selected.DisplayName}"
                : $"Chat with {selected.DisplayName} (collaboration ended)";

            MessageTextBox.IsEnabled = selected.CanSend;
            SendButton.IsEnabled = selected.CanSend;

            LoadMessages();
        }

        private void LoadMessages()
        {
            if (_selectedPartner == null)
                return;

            var conversation = _chatRepository.GetConversation(
                _currentUserId, _currentUserRole,
                _selectedPartner.UserId, _selectedPartner.Role);

            var display = conversation.Select(m => new ChatMessageDisplay
            {
                MessageText = m.MessageText,
                SentAt = m.SentAt,
                Alignment = (m.SenderId == _currentUserId && m.SenderRole == _currentUserRole) ? "Right" : "Left",
                BubbleColor = (m.SenderId == _currentUserId && m.SenderRole == _currentUserRole) ? "#DCF8C6" : "#FFFFFF"
            }).ToList();

            MessagesItemsControl.ItemsSource = display;

            NoMessagesText.Visibility = display.Any() ? Visibility.Collapsed : Visibility.Visible;

            ScrollToBottom();
        }

        private void ScrollToBottom()
        {
            Dispatcher.InvokeAsync(() =>
            {
                MessagesScrollViewer.ScrollToEnd();
            }, System.Windows.Threading.DispatcherPriority.ContextIdle);
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }
        }

        private void SendMessage()
        {
            if (_selectedPartner == null || !_selectedPartner.CanSend)
                return;

            var text = MessageTextBox.Text?.Trim();

            if (string.IsNullOrEmpty(text))
                return;

            var message = new ChatMessage
            {
                SenderId = _currentUserId,
                SenderRole = _currentUserRole,
                ReceiverId = _selectedPartner.UserId,
                ReceiverRole = _selectedPartner.Role,
                MessageText = text,
                SentAt = DateTime.Now,
                IsRead = false
            };

            _chatRepository.Add(message);

            MessageTextBox.Text = "";

            LoadMessages();
        }
    }
}