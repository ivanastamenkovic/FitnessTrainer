using FitnessTrainer.Helpers;
using FitnessTrainer.Windows.Shared;
using System.Windows;

namespace FitnessTrainer.Windows.Client
{
    public partial class ClientWindow : Window
    {
        public ClientWindow()
        {
            InitializeComponent();
        }

        private void EditProfile_Click(object sender, RoutedEventArgs e)
        {
            EditProfileWindow editProfileWindow = new EditProfileWindow();
            editProfileWindow.Show();        
        }

        private void BrowseTrainer_Click(object sender, RoutedEventArgs e)
        {
            BrowseTrainersWindow browseTrainersWindow = new BrowseTrainersWindow();
            browseTrainersWindow.Show();
        }

        private void MyRequests_Click(object sender, RoutedEventArgs e)
        {
            MyRequestsWindow myRequestsWindow = new MyRequestsWindow();
            myRequestsWindow.Show();
        }

        private void MyTrainings_Click(object sender, RoutedEventArgs e)
        {
            MyTrainingsWindow myTrainingsWindow = new MyTrainingsWindow();
            myTrainingsWindow.Show();
        }

        private void OpenChat_Click(object sender, RoutedEventArgs e)
        {
            OpenChatWindow openChatWindow = new OpenChatWindow();
            openChatWindow.Show();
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
