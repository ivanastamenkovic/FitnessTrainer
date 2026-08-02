using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;

namespace FitnessTrainer.Windows.Admin
{
    public partial class AddEquipmentWindow : Window
    {
        private readonly EquipmentRepository _equipmentRepository;

        public AddEquipmentWindow(EquipmentRepository equipmentRepository)
        {
            InitializeComponent();
            _equipmentRepository = equipmentRepository;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Equipment name is required.");
                return;
            }

            bool exists = _equipmentRepository.GetAll().Any(x =>
                x.Name.Trim().ToLower() == NameTextBox.Text.Trim().ToLower());

            if (exists)
            {
                MessageBox.Show("Equipment with this name already exists.");
                return;
            }

            _equipmentRepository.Add(new Equipment
            {
                Name = NameTextBox.Text
            });

            MessageBox.Show("Equipment added!");
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}