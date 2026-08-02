using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Trainer
{
    public class ClientTrainingsDisplay
    {
        public int ClientId { get; set; }

        public string ClientName { get; set; }

        public int Age { get; set; }

        public string Gender { get; set; }

        public double Height { get; set; }

        public double Weight { get; set; }

        public string HealthIssues { get; set; }

        public int TrainingsPerWeek { get; set; }

        public string Location { get; set; }

        public string PropsDisplay { get; set; }

        public bool IsActive { get; set; }

        public List<TrainingDisplay> Trainings { get; set; }
    }

    public class TrainingDisplay
    {
        public Training Source { get; set; }

        public int ExerciseCount { get; set; }

        public string StatusDisplay { get; set; }

        public string CompletedDateDisplay { get; set; }
    }

    public partial class ManageTrainingsWindow : Window
    {
        private readonly ClientRequestRepository _requestRepository;
        private readonly TrainingRepository _trainingRepository;
        private readonly PropsRepository _propsRepository;

        private int _trainerId;

        public ManageTrainingsWindow()
        {
            InitializeComponent();

            _requestRepository = new ClientRequestRepository();
            _trainingRepository = new TrainingRepository();
            _propsRepository = new PropsRepository();

            _trainerId = CurrentUser.LoggedUser.Id;

            LoadClients();
        }

        private void LoadClients()
        {
            var allProps = _propsRepository.GetAll();

            var requests = _requestRepository.GetByTrainerId(_trainerId)
                .Where(r => r.Client != null)
                .ToList();

            var activeClients = requests
                .Where(r => r.Status == RequestStatus.Accepted)
                .Select(r => r.Client)
                .GroupBy(c => c.Id)
                .Select(g => g.First())
                .ToList();

            var activeClientIds = activeClients.Select(c => c.Id).ToHashSet();

            var previousClients = requests
                .Where(r => r.Status == RequestStatus.Completed && !activeClientIds.Contains(r.Client.Id))
                .Select(r => r.Client)
                .GroupBy(c => c.Id)
                .Select(g => g.First())
                .ToList();

            ClientsItemsControl.ItemsSource = activeClients
                .Select(c => BuildDisplay(c, allProps, isActive: true))
                .ToList();

            PreviousClientsItemsControl.ItemsSource = previousClients
                .Select(c => BuildDisplay(c, allProps, isActive: false))
                .ToList();
        }

        private ClientTrainingsDisplay BuildDisplay(Models.Client client, IEnumerable<Prop> allProps, bool isActive)
        {
            var trainings = _trainingRepository
                .GetByClientId(client.Id)
                .Where(t => t.TrainerId == _trainerId)
                .OrderByDescending(t => t.Id)
                .Select(t => new TrainingDisplay
                {
                    Source = t,
                    ExerciseCount = t.TrainingExercises?.Count ?? 0,
                    StatusDisplay = t.IsCompleted ? "Completed" : "Pending",
                    CompletedDateDisplay = t.CompletedDate.HasValue
                        ? t.CompletedDate.Value.ToString("dd.MM.yyyy.")
                        : "-"
                })
                .ToList();

            var clientPropNames = client.HomePropIds != null && client.HomePropIds.Any()
                ? allProps.Where(p => client.HomePropIds.Contains(p.Id)).Select(p => p.Name)
                : Enumerable.Empty<string>();

            var age = DateTime.Now.Year - client.DateOfBirth.Year;
            if (client.DateOfBirth.Date > DateTime.Now.AddYears(-age))
                age--;

            return new ClientTrainingsDisplay
            {
                ClientId = client.Id,
                ClientName = $"{client.Name} {client.Surname}",
                Age = age,
                Gender = client.Gender.ToString(),
                Height = client.Height,
                Weight = client.Weight,
                HealthIssues = string.IsNullOrWhiteSpace(client.HealthIssues) ? "/" : client.HealthIssues,
                TrainingsPerWeek = client.TrainingsPerWeek,
                Location = client.GymTraining ? "Gym" : "Home",
                PropsDisplay = client.GymTraining
                    ? "/"
                    : (clientPropNames.Any() ? string.Join(", ", clientPropNames) : "/"),
                IsActive = isActive,
                Trainings = trainings
            };
        }

        private void AddTraining_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var selected = button?.DataContext as ClientTrainingsDisplay;

            if (selected == null)
                return;

            var window = new AddTrainingWindow(_trainerId, selected.ClientId);
            window.ShowDialog();

            LoadClients();
        }
    }
}