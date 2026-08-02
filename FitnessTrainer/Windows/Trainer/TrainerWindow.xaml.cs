using FitnessTrainer.Helpers;
using FitnessTrainer.Windows.Shared;
using System.Windows;

namespace FitnessTrainer.Windows.Trainer
{
    public partial class TrainerWindow : Window
    {
        public TrainerWindow()
        {
            InitializeComponent();
        }

        private void ViewClientRequests_Click(object sender, RoutedEventArgs e)
        {
            ViewClientRequestsWindow viewClientRequestsWindow = new ViewClientRequestsWindow();
            viewClientRequestsWindow.Show();
        }

        private void ManageExercises_Click(object sender, RoutedEventArgs e)
        {
            ManageExercisesWindow manageExercisesWindow = new ManageExercisesWindow();
            manageExercisesWindow.Show();
        }

        private void ManageTrainings_Click(object sender, RoutedEventArgs e)
        {
            ManageTrainingsWindow manageTrainingsWindow = new ManageTrainingsWindow();
            manageTrainingsWindow.Show();
        }

        private void OpenChat_Click(object sender, RoutedEventArgs e)
        {
            OpenChatWindow openChatWindow = new OpenChatWindow();
            openChatWindow.Show();
        }

        private void ViewRatings_Click(object sender, RoutedEventArgs e)
        {
            ViewRatingsWindow viewRatingsWindow = new ViewRatingsWindow();
            viewRatingsWindow.Show();
        }

        private void LogOut_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.LoggedUser = null;

            LogInWindow loginWindow = new LogInWindow();
            loginWindow.Show();

            this.Close();
        }
    }
}
