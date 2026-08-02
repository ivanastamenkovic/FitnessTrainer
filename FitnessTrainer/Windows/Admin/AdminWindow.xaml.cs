using FitnessTrainer.Helpers;
using System.Windows;

namespace FitnessTrainer.Windows.Admin
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
        }

        private void ManageTrainers_Click(object sender, RoutedEventArgs e)
        {
            ManageTrainersWindow window = new ManageTrainersWindow();
            window.ShowDialog();
        }

        private void ManageEquipment_Click(object sender, RoutedEventArgs e)
        {
            ManageEquipmentWindow window = new ManageEquipmentWindow();
            window.ShowDialog();
        }

        private void ManageProps_Click(object sender, RoutedEventArgs e)
        {
            ManagePropsWindow window = new ManagePropsWindow();
            window.ShowDialog();
        }

        private void ViewReports_Click(object sender, RoutedEventArgs e)
        {
            ReportsWindow window = new ReportsWindow();
            window.ShowDialog();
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
