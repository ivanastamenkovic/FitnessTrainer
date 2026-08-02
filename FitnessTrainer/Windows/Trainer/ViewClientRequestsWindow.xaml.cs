using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Windows;

namespace FitnessTrainer.Windows.Trainer
{
    public partial class ViewClientRequestsWindow : Window
    {
        private readonly ClientRequestRepository _requestRepository;

        public ViewClientRequestsWindow()
        {
            InitializeComponent();

            _requestRepository = new ClientRequestRepository();

            LoadRequests();
        }

        private void LoadRequests()
        {
            var trainerId = CurrentUser.LoggedUser.Id;

            var requests = _requestRepository.GetByTrainerId(trainerId);

            RequestsDataGrid.ItemsSource = requests;
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            var selected =
                RequestsDataGrid.SelectedItem as ClientRequest;

            if (selected == null)
            {
                MessageBox.Show("Select a client request first.");
                return;
            }

            selected.Status = RequestStatus.Accepted;

            _requestRepository.Update(selected);

            LoadRequests();

            MessageBox.Show("Client request accepted.");
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            var selected =
                RequestsDataGrid.SelectedItem as ClientRequest;

            if (selected == null)
            {
                MessageBox.Show("Select a client request first.");
                return;
            }

            selected.Status = RequestStatus.Rejected;

            _requestRepository.Update(selected);

            LoadRequests();

            MessageBox.Show("Client request rejected.");
        }
    }
}
