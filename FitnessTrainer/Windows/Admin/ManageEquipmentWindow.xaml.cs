using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace FitnessTrainer.Windows.Admin
{
    public partial class ManageEquipmentWindow : Window
    {
        private readonly EquipmentRepository _equipmentRepository = new EquipmentRepository();
        public ManageEquipmentWindow()
        {
            InitializeComponent();
            LoadEquipment();
        }

        private void LoadEquipment()
        {
            var equipment = _equipmentRepository.GetAll();

            var view = CollectionViewSource.GetDefaultView(equipment);

            view.Filter = FilterEquipment;

            EquipmentGrid.ItemsSource = view;
        }

        private bool FilterEquipment(object obj)
        {
            if (obj is not Equipment equipment)
                return false;

            if (string.IsNullOrWhiteSpace(SearchBox.Text))
                return true;

            return equipment.Name?.IndexOf(SearchBox.Text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CollectionViewSource.GetDefaultView(EquipmentGrid.ItemsSource)?.Refresh();
        }

        private void AddEquipment_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddEquipmentWindow(_equipmentRepository);
            window.ShowDialog();

            LoadEquipment();
        }

        private void EditEquipment_Click(object sender, RoutedEventArgs e)
        {
            var selected = EquipmentGrid.SelectedItem as Equipment;

            if (selected == null)
            {
                MessageBox.Show("Select equipment first.");
                return;
            }

            var window = new EditEquipmentWindow(selected, _equipmentRepository);
            window.ShowDialog();

            LoadEquipment();
        }

        private void DeleteEquipment_Click(object sender, RoutedEventArgs e)
        {
            Equipment selectedEquipment = EquipmentGrid.SelectedItem as Equipment;

            if (selectedEquipment == null)
            {
                MessageBox.Show("Select equipment first.");
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete this equipment?", "Delete Equipment", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _equipmentRepository.Delete(selectedEquipment.Id);

                LoadEquipment();

                MessageBox.Show("Equipment deleted.");
            }
        }
    }
}
