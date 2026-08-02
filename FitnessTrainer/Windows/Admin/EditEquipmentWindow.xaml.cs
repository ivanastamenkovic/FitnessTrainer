using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;

namespace FitnessTrainer.Windows.Admin
{
    public partial class EditEquipmentWindow : Window
    {
        private readonly Equipment _equipment;
        private readonly EquipmentRepository _equipmentRepository;

        public EditEquipmentWindow(Equipment equipment, EquipmentRepository equipmentRepository)
        {
            InitializeComponent();

            _equipment = equipment;
            _equipmentRepository = equipmentRepository;

            NameTextBox.Text = equipment.Name;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Equipment name is required.");
                return;
            }

            bool exists = _equipmentRepository.GetAll().Any(x =>
                x.Id != _equipment.Id &&
                x.Name.Trim().ToLower() == NameTextBox.Text.Trim().ToLower());

            if (exists)
            {
                MessageBox.Show("Equipment with this name already exists.");
                return;
            }

            _equipment.Name = NameTextBox.Text;

            _equipmentRepository.Update(_equipment);

            MessageBox.Show("Updated!");
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}