using FitnessTrainer.Repositories;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace FitnessTrainer.Windows.Admin
{
    public partial class ManageTrainersWindow : Window
    {
        private readonly TrainerRepository _trainerRepository;

        public ManageTrainersWindow()
        {
            InitializeComponent();

            _trainerRepository = new TrainerRepository();

            LoadTrainers();
        }

        private void LoadTrainers()
        {
            var trainers = _trainerRepository.GetAll();

            var view = CollectionViewSource.GetDefaultView(trainers);

            view.SortDescriptions.Clear();

            view.SortDescriptions.Add(
                new SortDescription(
                    "AverageRating",
                    ListSortDirection.Descending));

            view.SortDescriptions.Add(
                new SortDescription(
                    "Username",
                    ListSortDirection.Ascending));

            TrainersDataGrid.ItemsSource = view;
        }

        private void AddTrainer_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddTrainerWindow(_trainerRepository);
            window.ShowDialog();

            LoadTrainers();
        }

        private void EditTrainer_Click(object sender, RoutedEventArgs e)
        {
            var selectedTrainer = TrainersDataGrid.SelectedItem as Models.Trainer;

            if (selectedTrainer == null)
            {
                MessageBox.Show("Select trainer first.");
                return;
            }

            var window = new EditTrainerWindow(selectedTrainer, _trainerRepository);
            window.ShowDialog();

            LoadTrainers();
        }

        private void DeleteTrainer_Click(object sender, RoutedEventArgs e)
        {
            Models.Trainer selectedTrainer = TrainersDataGrid.SelectedItem as Models.Trainer;

            if (selectedTrainer == null)
            {
                MessageBox.Show("Select trainer first.");
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete this trainer?", "Delete Trainer", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _trainerRepository.Delete(selectedTrainer.Id);

                LoadTrainers();

                MessageBox.Show("Trainer deleted.");
            }
        }
    }
}
