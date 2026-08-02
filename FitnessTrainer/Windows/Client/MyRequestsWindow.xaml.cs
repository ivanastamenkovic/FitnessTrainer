using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Client
{
    public class ClientRequestDisplay
    {
        public ClientRequest Source { get; set; }

        public string TrainerName { get; set; }

        public string StatusDisplay { get; set; }

        public DateTime RequestDate { get; set; }

        public int TrainingsPerWeek { get; set; }

        public bool GymTraining { get; set; }

        public string Location { get; set; }

        public string PropsDisplay { get; set; }

        public bool CanRate { get; set; }
    }

    public partial class MyRequestsWindow : Window
    {
        private readonly ClientRequestRepository _requestRepository;
        private readonly TrainerRepository _trainerRepository;

        private Models.Client _currentClient;

        public MyRequestsWindow()
        {
            InitializeComponent();

            _requestRepository = new ClientRequestRepository();
            _trainerRepository = new TrainerRepository();

            _currentClient = CurrentUser.LoggedUser as Models.Client;

            LoadRequests();
        }
        
        private void LoadRequests()
        {
            if (_currentClient == null)
                return;
            
            var requests = _requestRepository.GetByClientId(_currentClient.Id);

            var trainers = _trainerRepository.GetAll();

            var display = requests.Select(r =>
            {
                var trainer = trainers.FirstOrDefault(t => t.Id == r.TrainerId);

                bool alreadyRated = trainer?.Ratings != null && trainer.Ratings.Any(rt =>
                rt.Type == RatingType.Trainer && rt.ClientId == _currentClient.Id);
                
                return new ClientRequestDisplay
                {
                    Source = r,
                    TrainerName = trainer != null ? $"{trainer.Name} {trainer.Surname}" : "(unknown)",
                    StatusDisplay = r.Status.ToString(),
                    RequestDate = r.RequestDate,
                    TrainingsPerWeek = r.TrainingsPerWeek,
                    GymTraining = r.GymTraining,
                    Location = r.Location,
                    PropsDisplay = r.PropsDisplay,
                    CanRate = r.Status == RequestStatus.Accepted && !alreadyRated
                };
            }).ToList();
            
            RequestsItemsControl.ItemsSource = display;
        }
        
        private void RateTrainer_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var selected = button?.DataContext as ClientRequestDisplay;
            
            if (selected == null)
                return;
            
            var trainer = _trainerRepository.GetAll().FirstOrDefault(t => t.Id == selected.Source.TrainerId);
            
            if (trainer == null)
                return;
            
            var window = new RateTrainerWindow(selected.Source, trainer, _currentClient.Id, _requestRepository, _trainerRepository);
            
            window.ShowDialog();

            LoadRequests();
        }
    }
}
