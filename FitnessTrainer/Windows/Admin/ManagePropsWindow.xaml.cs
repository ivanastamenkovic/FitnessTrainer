using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace FitnessTrainer.Windows.Admin
{
    public partial class ManagePropsWindow : Window
    {
        private readonly PropsRepository _propsRepository = new PropsRepository();

        public ManagePropsWindow()
        {
            InitializeComponent();
            LoadProps();
        }

        private void LoadProps()
        {
            var props = _propsRepository.GetAll();

            var view = CollectionViewSource.GetDefaultView(props);

            view.Filter = FilterProps;

            PropsGrid.ItemsSource = view;
        }

        private bool FilterProps(object obj)
        {
            if (obj is not Prop prop)
                return false;

            if (string.IsNullOrWhiteSpace(SearchBox.Text))
                return true;

            return prop.Name?.IndexOf(SearchBox.Text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CollectionViewSource.GetDefaultView(PropsGrid.ItemsSource)?.Refresh();
        }

        private void AddProps_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddPropWindow(_propsRepository);
            window.ShowDialog();

            LoadProps();
        }

        private void EditProps_Click(object sender, RoutedEventArgs e)
        {
            var selected = PropsGrid.SelectedItem as Prop;

            if (selected == null)
            {
                MessageBox.Show("Select prop first.");
                return;
            }

            var window = new EditPropWindow(selected, _propsRepository);
            window.ShowDialog();

            LoadProps();
        }

        private void DeleteProps_Click(object sender, RoutedEventArgs e)
        {
            Prop selectedProp = PropsGrid.SelectedItem as Prop;

            if (selectedProp == null)
            {
                MessageBox.Show("Select prop first.");
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete this prop?", "Delete Prop", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _propsRepository.Delete(selectedProp.Id);

                LoadProps();

                MessageBox.Show("Prop deleted.");
            }
        }
    }
}