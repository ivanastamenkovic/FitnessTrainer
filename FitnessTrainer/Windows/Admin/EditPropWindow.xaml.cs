using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;

namespace FitnessTrainer.Windows.Admin
{
    public partial class EditPropWindow : Window
    {
        private readonly Prop _prop;
        private readonly PropsRepository _propsRepository;

        public EditPropWindow(Prop prop, PropsRepository propsRepository)
        {
            InitializeComponent();

            _prop = prop;
            _propsRepository = propsRepository;

            NameTextBox.Text = prop.Name;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Prop name is required.");
                return;
            }

            bool exists = _propsRepository.GetAll().Any(x =>
                x.Id != _prop.Id &&
                x.Name.Trim().ToLower() == NameTextBox.Text.Trim().ToLower());

            if (exists)
            {
                MessageBox.Show("Prop with this name already exists.");
                return;
            }

            _prop.Name = NameTextBox.Text;

            _propsRepository.Update(_prop);

            MessageBox.Show("Updated!");
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
