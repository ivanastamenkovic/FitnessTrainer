using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;

namespace FitnessTrainer.Windows.Admin
{
    public partial class AddPropWindow : Window
    {
        private readonly PropsRepository _propsRepository;

        public AddPropWindow(PropsRepository propsRepository)
        {
            InitializeComponent();
            _propsRepository = propsRepository;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Prop name is required.");
                return;
            }

            bool exists = _propsRepository.GetAll().Any(x =>
                x.Name.Trim().ToLower() == NameTextBox.Text.Trim().ToLower());

            if (exists)
            {
                MessageBox.Show("Prop with this name already exists.");
                return;
            }

            _propsRepository.Add(new Prop
            {
                Name = NameTextBox.Text
            });

            MessageBox.Show("Prop added!");
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}