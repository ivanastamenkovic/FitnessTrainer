using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Client
{
    public class TrainingExerciseDisplay : INotifyPropertyChanged
    {
        public TrainingExercise Source { get; set; }

        public string ExerciseName { get; set; }

        public int Repetitions => Source.Repetitions;
        public int Sets => Source.Sets;
        public int DurationMinutes => Source.DurationMinutes;

        public List<int> RatingOptions { get; } = new List<int> { 1, 2, 3, 4, 5 };

        public bool IsEditable { get; set; }

        private int rating;
        public int Rating
        {
            get => rating;
            set
            {
                rating = value;
                Source.Rating = value;
                OnPropertyChanged(nameof(Rating));
            }
        }

        private string comment;
        public string Comment
        {
            get => comment;
            set
            {
                comment = value;
                Source.Comment = value;
                OnPropertyChanged(nameof(Comment));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class TrainingDisplay
    {
        public Training Source { get; set; }

        public string DisplayText { get; set; }
    }

    public partial class MyTrainingsWindow : Window
    {
        private readonly TrainingRepository _trainingRepository;
        private readonly ExerciseRepository _exerciseRepository;
        private readonly TrainerRepository _trainerRepository;

        private Models.Client _currentClient;

        private ObservableCollection<TrainingExerciseDisplay> _currentExercises;
        private Training _selectedTraining;

        public MyTrainingsWindow()
        {
            InitializeComponent();

            _trainingRepository = new TrainingRepository();
            _exerciseRepository = new ExerciseRepository();
            _trainerRepository = new TrainerRepository();

            _currentClient = CurrentUser.LoggedUser as Models.Client;

            OverallRatingComboBox.ItemsSource = new List<int> { 1, 2, 3, 4, 5 };

            LoadTrainings();
        }

        private void LoadTrainings()
        {
            if (_currentClient == null)
                return;

            var trainings = _trainingRepository.GetByClientId(_currentClient.Id)
                .OrderBy(t => t.IsCompleted)
                .ThenByDescending(t => t.Id)
                .ToList();

            var display = trainings.Select(t => new TrainingDisplay
            {
                Source = t,
                DisplayText = t.IsCompleted
                    ? $"Training #{t.Id} - Completed ({t.CompletedDate:dd.MM.yyyy})"
                    : $"Training #{t.Id} - Pending"
            }).ToList();

            TrainingsListBox.ItemsSource = display;
        }

        private void TrainingsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = TrainingsListBox.SelectedItem as TrainingDisplay;

            if (selected == null)
            {
                ExercisesDataGrid.ItemsSource = null;
                TrainingHeaderText.Text = "";
                SubmitButton.IsEnabled = false;
                return;
            }

            _selectedTraining = selected.Source;

            bool isEditable = !_selectedTraining.IsCompleted;

            TrainingHeaderText.Text = isEditable
                ? $"Training #{_selectedTraining.Id} (not yet completed)"
                : $"Training #{_selectedTraining.Id} (completed on {_selectedTraining.CompletedDate:dd.MM.yyyy})";

            var exercises = _exerciseRepository.GetAll();

            _currentExercises = new ObservableCollection<TrainingExerciseDisplay>(
                _selectedTraining.TrainingExercises.Select(te => new TrainingExerciseDisplay
                {
                    Source = te,
                    ExerciseName = exercises.FirstOrDefault(ex => ex.Id == te.ExerciseId)?.Name ?? "(unknown)",
                    Rating = te.Rating,
                    Comment = te.Comment,
                    IsEditable = isEditable
                }));

            ExercisesDataGrid.ItemsSource = _currentExercises;

            OverallRatingComboBox.SelectedItem = _selectedTraining.OverallRating > 0
                ? (int?)_selectedTraining.OverallRating
                : null;

            OverallCommentTextBox.Text = _selectedTraining.OverallComment;

            OverallRatingComboBox.IsEnabled = isEditable;
            OverallCommentTextBox.IsEnabled = isEditable;
            SubmitButton.IsEnabled = isEditable;
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTraining == null)
                return;

            if (_currentExercises.Any(ex => ex.Rating < 1 || ex.Rating > 5))
            {
                MessageBox.Show("Please rate every exercise (1-5) before submitting.");
                return;
            }

            if (OverallRatingComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please give an overall rating for the training (1-5).");
                return;
            }

            _selectedTraining.IsCompleted = true;
            _selectedTraining.CompletedDate = DateTime.Now;
            _selectedTraining.OverallRating = (int)OverallRatingComboBox.SelectedItem;
            _selectedTraining.OverallComment = OverallCommentTextBox.Text;

            _trainingRepository.Update(_selectedTraining);

            var newRatings = new List<Rating>();

            foreach (var ex in _currentExercises)
            {
                newRatings.Add(new Rating
                {
                    ClientId = _currentClient.Id,
                    TrainerId = _selectedTraining.TrainerId,
                    TrainingId = _selectedTraining.Id,
                    ExerciseId = ex.Source.ExerciseId,
                    Type = RatingType.Exercise,
                    Score = ex.Rating,
                    Comment = ex.Comment,
                    Date = DateTime.Now
                });
            }

            newRatings.Add(new Rating
            {
                ClientId = _currentClient.Id,
                TrainerId = _selectedTraining.TrainerId,
                TrainingId = _selectedTraining.Id,
                ExerciseId = 0,
                Type = RatingType.Training,
                Score = _selectedTraining.OverallRating,
                Comment = _selectedTraining.OverallComment,
                Date = DateTime.Now
            });

            _trainerRepository.AddRatings(_selectedTraining.TrainerId, newRatings);

            MessageBox.Show("Training marked as completed. Thank you for your feedback!");

            LoadTrainings();

            ExercisesDataGrid.ItemsSource = null;
            TrainingHeaderText.Text = "";
            SubmitButton.IsEnabled = false;
        }
    }
}
