using FitnessTrainer.Models;
using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Windows;

namespace FitnessTrainer.Windows.Client
{
    public partial class RateTrainerWindow : Window
    {
        private readonly ClientRequest _request;
        private readonly Models.Trainer _trainer;
        private readonly int _clientId;

        private readonly ClientRequestRepository _requestRepository;
        private readonly TrainerRepository _trainerRepository;

        public bool RatingSubmitted { get; private set; }

        public RateTrainerWindow(ClientRequest request, Models.Trainer trainer, int clientId,
            ClientRequestRepository requestRepository, TrainerRepository trainerRepository)
        {
            InitializeComponent();

            _request = request;
            _trainer = trainer;
            _clientId = clientId;
            _requestRepository = requestRepository;
            _trainerRepository = trainerRepository;

            HeaderText.Text = $"Rate {trainer.Name} {trainer.Surname}";

            RatingComboBox.ItemsSource = new List<int> { 1, 2, 3, 4, 5 };
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (RatingComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a rating (1-5).");
                return;
            }

            var result = MessageBox.Show(
                "This will end your collaboration with this trainer and submit your final rating. Continue?",
                "Finish Collaboration",
                MessageBoxButton.YesNo);

            if (result != MessageBoxResult.Yes)
                return;

            _request.Status = RequestStatus.Completed;
            _requestRepository.Update(_request);

            var rating = new Rating
            {
                ClientId = _clientId,
                TrainerId = _trainer.Id,
                TrainingId = 0,
                ExerciseId = 0,
                Type = RatingType.Trainer,
                Score = (int)RatingComboBox.SelectedItem,
                Comment = CommentTextBox.Text,
                Date = DateTime.Now
            };

            _trainerRepository.AddRatings(_trainer.Id, new List<Rating> { rating });

            RatingSubmitted = true;

            MessageBox.Show("Collaboration finished. Thank you for rating your trainer!");

            Close();
        }
    }
}
