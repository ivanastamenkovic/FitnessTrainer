using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Trainer
{
    public class TrainingExerciseDisplay
    {
        public int ExerciseId { get; set; }

        public string ExerciseName { get; set; }

        public int Repetitions { get; set; }

        public int Sets { get; set; }

        public int DurationMinutes { get; set; }
    }

    public partial class AddTrainingWindow : Window
    {
        private readonly int _trainerId;
        private readonly int _clientId;

        private readonly ExerciseRepository _exerciseRepository;
        private readonly TrainingRepository _trainingRepository;

        private readonly ObservableCollection<TrainingExerciseDisplay> _selectedExercises
            = new ObservableCollection<TrainingExerciseDisplay>();

        public AddTrainingWindow(int trainerId, int clientId)
        {
            InitializeComponent();

            _trainerId = trainerId;
            _clientId = clientId;

            _exerciseRepository = new ExerciseRepository();
            _trainingRepository = new TrainingRepository();

            ExerciseComboBox.ItemsSource = _exerciseRepository.GetAll();
            ExerciseComboBox.DisplayMemberPath = "Name";

            SelectedExercisesDataGrid.ItemsSource = _selectedExercises;
        }

        private void AddExercise_Click(object sender, RoutedEventArgs e)
        {
            var exercise = ExerciseComboBox.SelectedItem as Exercise;

            if (exercise == null)
            {
                MessageBox.Show("Select an exercise first.");
                return;
            }

            if (!int.TryParse(RepetitionsTextBox.Text, out int repetitions) || repetitions <= 0)
            {
                MessageBox.Show("Enter a valid number of repetitions.");
                return;
            }

            if (!int.TryParse(SetsTextBox.Text, out int sets) || sets <= 0)
            {
                MessageBox.Show("Enter a valid number of sets.");
                return;
            }

            if (!int.TryParse(DurationTextBox.Text, out int duration) || duration <= 0)
            {
                MessageBox.Show("Enter a valid duration.");
                return;
            }

            _selectedExercises.Add(new TrainingExerciseDisplay
            {
                ExerciseId = exercise.Id,
                ExerciseName = exercise.Name,
                Repetitions = repetitions,
                Sets = sets,
                DurationMinutes = duration
            });

            ExerciseComboBox.SelectedItem = null;
            RepetitionsTextBox.Text = "";
            SetsTextBox.Text = "";
            DurationTextBox.Text = "";
        }

        private void RemoveExercise_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext as TrainingExerciseDisplay;

            if (item != null)
                _selectedExercises.Remove(item);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!_selectedExercises.Any())
            {
                MessageBox.Show("Add at least one exercise to the training.");
                return;
            }

            var training = new Training
            {
                TrainerId = _trainerId,
                ClientId = _clientId,
                IsCompleted = false,
                TrainingExercises = _selectedExercises.Select(x => new TrainingExercise
                {
                    ExerciseId = x.ExerciseId,
                    Repetitions = x.Repetitions,
                    Sets = x.Sets,
                    DurationMinutes = x.DurationMinutes
                }).ToList()
            };

            _trainingRepository.Add(training);

            MessageBox.Show("Training created successfully!");
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to discard this training?", "Cancel", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
                Close();
        }
    }
}