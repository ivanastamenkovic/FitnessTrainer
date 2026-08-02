using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;

namespace FitnessTrainer.Windows.Trainer
{
    public partial class ManageExercisesWindow : Window
    {
        private readonly ExerciseRepository _exerciseRepository = new();
        private readonly EquipmentRepository _equipmentRepository = new();
        private readonly PropsRepository _propsRepository = new();

        public ManageExercisesWindow()
        {
            InitializeComponent();
            LoadExercises();
        }

        private void LoadExercises()
        {
            ExercisesDataGrid.ItemsSource =
                _exerciseRepository.GetAll()
                .OrderBy(e => e.Name)
                .ToList();
        }

        private void AddExercise_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddExerciseWindow(_exerciseRepository, _equipmentRepository, _propsRepository);
            window.ShowDialog();

            LoadExercises();
        }

        private void EditExercise_Click(object sender, RoutedEventArgs e)
        {
            var selectedExercise = ExercisesDataGrid.SelectedItem as Exercise;

            if (selectedExercise == null)
            {
                MessageBox.Show("Select exercise first.");
                return;
            }

            var window = new EditExerciseWindow(selectedExercise, _exerciseRepository, _equipmentRepository, _propsRepository);
            window.ShowDialog();

            LoadExercises();
        }

        private void DeleteExercise_Click(object sender, RoutedEventArgs e)
        {
            var selectedExercise = ExercisesDataGrid.SelectedItem as Exercise;

            if (selectedExercise == null)
            {
                MessageBox.Show("Select exercise first.");
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete this exercise?", "Delete Exercise", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _exerciseRepository.Delete(selectedExercise.Id);

                LoadExercises();

                MessageBox.Show("Exercise deleted.");
            }
        }
    }
}