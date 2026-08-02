using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Admin
{
    public partial class EditTrainerWindow : Window
    {

        private readonly TrainerRepository _trainerRepository;
        private readonly Models.Trainer _trainer;

        public EditTrainerWindow(
            Models.Trainer trainer,
            TrainerRepository trainerRepository)
        {
            InitializeComponent();

            _trainer = trainer;
            _trainerRepository = trainerRepository;

            GenderComboBox.ItemsSource = Enum.GetValues(typeof(Gender));

            UsernameTextBox.Text = trainer.Username;
            PasswordBox.Password = trainer.Password;

            NameTextBox.Text = trainer.Name;
            SurnameTextBox.Text = trainer.Surname;

            DatePicker.SelectedDate = trainer.DateOfBirth;
            GenderComboBox.SelectedItem = trainer.Gender;

            SpecialtyTextBox.Text = trainer.Specialty;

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

            LicenseComboBox.SelectedValue = trainer.License;

            BiographyTextBox.Text = trainer.Biography;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _trainer.Username = UsernameTextBox.Text;
            _trainer.Password = PasswordBox.Password;

            _trainer.Name = NameTextBox.Text;
            _trainer.Surname = SurnameTextBox.Text;

            _trainer.DateOfBirth = DatePicker.SelectedDate ?? DateTime.Now;

            _trainer.Gender = (Gender)GenderComboBox.SelectedItem;

            _trainer.Specialty = SpecialtyTextBox.Text;
            _trainer.License =
                (TrainerLicense)LicenseComboBox.SelectedValue;
            _trainer.Biography = BiographyTextBox.Text;

            _trainerRepository.Update(_trainer);

            MessageBox.Show("Trainer updated successfully!");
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
