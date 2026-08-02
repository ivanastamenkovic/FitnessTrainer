using FitnessTrainer.Helpers;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Client
{
    public partial class BrowseTrainersWindow : Window
    {
        private readonly TrainerRepository _trainerRepository;

        public BrowseTrainersWindow()
        {
            InitializeComponent();

            _trainerRepository = new TrainerRepository();

            TrainersItemsControl.ItemsSource = _trainerRepository.GetAll();
        }

        private void SendRequest_Click(object sender, RoutedEventArgs e)
        {
            var trainer =
                (sender as Button).DataContext as Models.Trainer;

            Models.Client client =
                CurrentUser.LoggedUser as Models.Client;

            var window = new SendRequestWindow(
                trainer,
                client);

            window.ShowDialog();
        }
    }
}
