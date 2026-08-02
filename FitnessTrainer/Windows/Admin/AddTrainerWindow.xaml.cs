using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Admin
{
    public partial class AddTrainerWindow : Window
    {
        private readonly TrainerRepository _trainerRepository;

        public AddTrainerWindow(TrainerRepository trainerRepository)
        {
            InitializeComponent();

            _trainerRepository = trainerRepository;

            GenderComboBox.ItemsSource = Enum.GetValues(typeof(Gender));

            LicenseComboBox.ItemsSource =
                Enum.GetValues(typeof(TrainerLicense))
                    .Cast<TrainerLicense>()
                    .Select(x => new
                    {
                        Value = x,
                        Display = Helpers.EnumHelper.GetDescription(x)
                    })
                    .ToList();

            LicenseComboBox.DisplayMemberPath = "Display";
            LicenseComboBox.SelectedValuePath = "Value";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                MessageBox.Show("Username is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Password is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(SurnameTextBox.Text))
            {
                MessageBox.Show("Name and surname are required.");
                return;
            }

            if (DatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please select a date of birth.");
                return;
            }

            if (GenderComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a gender.");
                return;
            }

            if (LicenseComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a license.");
                return;
            }

            var trainer = new Models.Trainer
            {
                Username = UsernameTextBox.Text,
                Password = PasswordBox.Password,

                Name = NameTextBox.Text,
                Surname = SurnameTextBox.Text,

                Specialty = SpecialtyTextBox.Text,
                Biography = BiographyTextBox.Text,

                DateOfBirth = DatePicker.SelectedDate.Value,

                Gender = (Gender)GenderComboBox.SelectedItem,

                License = (TrainerLicense)LicenseComboBox.SelectedValue,
            };

            _trainerRepository.Add(trainer);

            MessageBox.Show("Trainer added successfully!");
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to discard changes?", "Cancel", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }
    }
}
