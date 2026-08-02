using FitnessTrainer.Helpers;
using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Trainer
{
    public class RatingDisplay
    {
        public RatingType Type { get; set; }

        public string TypeDisplay => Type.ToString();

        public string ClientName { get; set; }

        public string Context { get; set; }

        public int Score { get; set; }

        public string Comment { get; set; }

        public DateTime Date { get; set; }

        public string DateDisplay => Date.ToString("dd.MM.yyyy.");
    }

    public partial class ViewRatingsWindow : Window
    {
        private readonly TrainerRepository _trainerRepository;
        private readonly ClientRepository _clientRepository;
        private readonly ExerciseRepository _exerciseRepository;

        private Models.Trainer _currentTrainer;

        private List<RatingDisplay> _allRatings;

        public ViewRatingsWindow()
        {
            InitializeComponent();

            _trainerRepository = new TrainerRepository();
            _clientRepository = new ClientRepository();
            _exerciseRepository = new ExerciseRepository();

            _currentTrainer = CurrentUser.LoggedUser as Models.Trainer;

            TypeFilterComboBox.ItemsSource = new List<string> { "All", "Exercise", "Training", "Trainer" };
            TypeFilterComboBox.SelectedIndex = 0;

            LoadRatings();
        }

        private void LoadRatings()
        {
            if (_currentTrainer == null)
                return;

            var trainer = _trainerRepository.GetAll()
                .FirstOrDefault(t => t.Id == _currentTrainer.Id);

            if (trainer == null)
                return;

            var clients = _clientRepository.GetAll();
            var exercises = _exerciseRepository.GetAll();

            _allRatings = trainer.Ratings.Select(r =>
            {
                var client = clients.FirstOrDefault(c => c.Id == r.ClientId);

                string context = r.Type switch
                {
                    RatingType.Exercise => exercises.FirstOrDefault(ex => ex.Id == r.ExerciseId)?.Name ?? "(unknown exercise)",
                    RatingType.Training => $"Training #{r.TrainingId}",
                    RatingType.Trainer => "Overall trainer rating",
                    _ => ""
                };

                return new RatingDisplay
                {
                    Type = r.Type,
                    ClientName = client != null ? $"{client.Name} {client.Surname}" : "(unknown client)",
                    Context = context,
                    Score = r.Score,
                    Comment = r.Comment,
                    Date = r.Date
                };
            })
            .OrderByDescending(r => r.Date)
            .ToList();

            ApplyFilter();
        }

        private void TypeFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_allRatings == null)
                return;

            string filter = TypeFilterComboBox.SelectedItem as string;

            var filtered = filter == "All"
                ? _allRatings
                : _allRatings.Where(r => r.TypeDisplay == filter).ToList();

            RatingsDataGrid.ItemsSource = filtered;

            if (filtered.Count > 0)
            {
                RatingsDataGrid.Visibility = Visibility.Visible;
                EmptyStateText.Visibility = Visibility.Collapsed;

                double avg = filtered.Average(r => r.Score);
                AverageText.Text = $"Average score (shown rows): {avg:0.00}";
            }
            else
            {
                RatingsDataGrid.Visibility = Visibility.Collapsed;
                EmptyStateText.Visibility = Visibility.Visible;

                AverageText.Text = "";
            }
        }
    }
}
