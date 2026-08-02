using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows
{
    public partial class LogInWindow : Window
    {
        private readonly AdminRepository _adminRepository = new AdminRepository();
        private readonly ClientRepository _clientRepository = new ClientRepository();
        private readonly TrainerRepository _trainerRepository = new TrainerRepository();

        public LogInWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            User user = null;

            var admin = _adminRepository.GetAll()
                .FirstOrDefault(a =>
                    a.Username == username &&
                    a.Password == password);

            if (admin != null)
            {
                user = admin;
            }

            if (user == null)
            {
                var trainer = _trainerRepository.GetAll()
                    .FirstOrDefault(t =>
                        t.Username == username &&
                        t.Password == password);

                if (trainer != null)
                    user = trainer;
            }

            if (user == null)
            {
                var client = _clientRepository.GetAll()
                    .FirstOrDefault(c =>
                        c.Username == username &&
                        c.Password == password);

                if (client != null)
                    user = client;
            }

            if (user == null)
            {
                MessageBox.Show("Invalid username or password.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CurrentUser.LoggedUser = user;

            if (user is Models.Admin)
            {
                Admin.AdminWindow adminWindow = new Admin.AdminWindow();
                adminWindow.Show();
            }
            else if (user is Models.Trainer)
            {
                Trainer.TrainerWindow trainerWindow = new Trainer.TrainerWindow();
                trainerWindow.Show();
            }
            else if (user is Models.Client)
            {
                Client.ClientWindow clientWindow = new Client.ClientWindow();
                clientWindow.Show();
            }

            this.Close();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }

    }
}
