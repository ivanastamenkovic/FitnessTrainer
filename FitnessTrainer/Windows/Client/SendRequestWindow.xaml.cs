using FitnessTrainer.Models;
using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Client
{
    public partial class SendRequestWindow : Window
    {
        private readonly Models.Trainer _trainer;
        private readonly Models.Client _client;

        private readonly PropsRepository _propsRepository;
        private readonly ClientRequestRepository _requestRepository;

        public SendRequestWindow(Models.Trainer trainer, Models.Client client)
        {
            InitializeComponent();

            _trainer = trainer;
            _client = client;

            _propsRepository = new PropsRepository();
            _requestRepository = new ClientRequestRepository();

            PropsListBox.ItemsSource =
                _propsRepository.GetAll();

            TrainingsPerWeekComboBox.SelectedIndex = 2;

            GymRadioButton.IsChecked = true;

            ClearForm();
        }

        private void ClearForm()
        {
            TrainingsPerWeekComboBox.SelectedItem = null;
            TrainingsPerWeekComboBox.SelectedIndex = -1;
            TrainingsPerWeekComboBox.Text = "";

            GymRadioButton.IsChecked = false;
            HomeRadioButton.IsChecked = false;

            PropsListBox.UnselectAll();

            PropsPanel.Visibility = Visibility.Collapsed;
        }

        private void TrainingType_Checked(object sender, RoutedEventArgs e)
        {
            if (HomeRadioButton.IsChecked == true)
            {
                PropsPanel.Visibility = Visibility.Visible;
            }
            else
            {
                PropsPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void SendRequest_Click(object sender, RoutedEventArgs e)
        {
            if (TrainingsPerWeekComboBox.SelectedItem == null)
            {
                MessageBox.Show("Select trainings per week.");
                return;
            }

            int trainingsPerWeek = int.Parse(
                ((ComboBoxItem)TrainingsPerWeekComboBox.SelectedItem)
                .Content.ToString());

            bool gymTraining =
                GymRadioButton.IsChecked == true;

            List<Prop> selectedProps =
                PropsListBox.SelectedItems
                .Cast<Prop>()
                .ToList();

            ClientRequest request = new ClientRequest
            {
                ClientId = _client.Id,
                TrainerId = _trainer.Id,

                TrainingsPerWeek = trainingsPerWeek,
                GymTraining = gymTraining,

                AvailableProps = selectedProps,

                Status = RequestStatus.Pending
            };

            _requestRepository.Add(request);

            MessageBox.Show("Request sent successfully!");

            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
