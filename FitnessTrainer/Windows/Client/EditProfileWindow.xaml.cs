using FitnessTrainer.Helpers;
using FitnessTrainer.Models.Enums;
using FitnessTrainer.Repositories;
using System.ComponentModel;
using System.Globalization;
using System.Windows;

namespace FitnessTrainer.Windows.Client
{
    public class PropSelection : INotifyPropertyChanged
    {
        public int Id { get; set; }

        public string Name { get; set; }

        private bool isSelected;
        public bool IsSelected
        {
            get => isSelected;
            set
            {
                isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public partial class EditProfileWindow : Window
    {
        private readonly ClientRepository _clientRepository;
        private readonly PropsRepository _propsRepository;

        private Models.Client _client;

        private List<PropSelection> _propSelections;

        public EditProfileWindow()
        {
            InitializeComponent();

            _clientRepository = new ClientRepository();
            _propsRepository = new PropsRepository();

            _client = CurrentUser.LoggedUser as Models.Client;

            GenderComboBox.ItemsSource = Enum.GetValues(typeof(Gender));

            LoadProps();
            LoadClientData();
        }

        private void LoadProps()
        {
            var allProps = _propsRepository.GetAll();

            _propSelections = allProps.Select(p => new PropSelection
            {
                Id = p.Id,
                Name = p.Name,
                IsSelected = _client?.HomePropIds?.Contains(p.Id) ?? false
            }).ToList();

            PropsItemsControl.ItemsSource = _propSelections;
        }

        private void LoadClientData()
        {
            if (_client == null)
                return;

            NameTextBox.Text = _client.Name;
            SurnameTextBox.Text = _client.Surname;
            DateOfBirthPicker.SelectedDate = _client.DateOfBirth;
            GenderComboBox.SelectedItem = _client.Gender;

            HeightTextBox.Text = _client.Height.ToString(CultureInfo.InvariantCulture);
            WeightTextBox.Text = _client.Weight.ToString(CultureInfo.InvariantCulture);

            WaistTextBox.Text = _client.Waist.ToString(CultureInfo.InvariantCulture);
            ChestTextBox.Text = _client.Chest.ToString(CultureInfo.InvariantCulture);
            HipsTextBox.Text = _client.Hips.ToString(CultureInfo.InvariantCulture);
            ArmTextBox.Text = _client.Arm.ToString(CultureInfo.InvariantCulture);
            ThighTextBox.Text = _client.Thigh.ToString(CultureInfo.InvariantCulture);

            HealthIssuesTextBox.Text = _client.HealthIssues;

            TrainingsPerWeekComboBox.Text = _client.TrainingsPerWeek.ToString();

            if (_client.GymTraining)
                GymRadioButton.IsChecked = true;
            else
                HomeRadioButton.IsChecked = true;

            var visibility = _client.GymTraining ? Visibility.Collapsed : Visibility.Visible;
            PropsLabel.Visibility = visibility;
            PropsItemsControl.Visibility = visibility;
        }

        private void LocationRadio_Checked(object sender, RoutedEventArgs e)
        {
            var visibility = HomeRadioButton.IsChecked == true
                ? Visibility.Visible
                : Visibility.Collapsed;

            PropsLabel.Visibility = visibility;
            PropsItemsControl.Visibility = visibility;
        }

        private bool TryParseDouble(string text, out double value)
            => double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out value);

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_client == null)
                return;

            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(SurnameTextBox.Text))
            {
                MessageBox.Show("Name and surname are required.");
                return;
            }

            if (DateOfBirthPicker.SelectedDate == null)
            {
                MessageBox.Show("Please select your date of birth.");
                return;
            }

            if (GenderComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select your gender.");
                return;
            }

            if (!TryParseDouble(HeightTextBox.Text, out double height) ||
                !TryParseDouble(WeightTextBox.Text, out double weight))
            {
                MessageBox.Show("Height and weight must be valid numbers.");
                return;
            }

            TryParseDouble(WaistTextBox.Text, out double waist);
            TryParseDouble(ChestTextBox.Text, out double chest);
            TryParseDouble(HipsTextBox.Text, out double hips);
            TryParseDouble(ArmTextBox.Text, out double arm);
            TryParseDouble(ThighTextBox.Text, out double thigh);

            if (!int.TryParse(TrainingsPerWeekComboBox.Text, out int trainingsPerWeek) || trainingsPerWeek < 0)
            {
                MessageBox.Show("Trainings per week must be a valid non-negative number.");
                return;
            }

            _client.Name = NameTextBox.Text.Trim();
            _client.Surname = SurnameTextBox.Text.Trim();
            _client.DateOfBirth = DateOfBirthPicker.SelectedDate.Value;
            _client.Gender = (Gender)GenderComboBox.SelectedItem;

            _client.Height = height;
            _client.Weight = weight;
            _client.Waist = waist;
            _client.Chest = chest;
            _client.Hips = hips;
            _client.Arm = arm;
            _client.Thigh = thigh;

            _client.HealthIssues = HealthIssuesTextBox.Text;
            _client.TrainingsPerWeek = trainingsPerWeek;

            _client.GymTraining = GymRadioButton.IsChecked == true;

            _client.HomePropIds = _client.GymTraining
                ? new List<int>()
                : _propSelections.Where(p => p.IsSelected).Select(p => p.Id).ToList();

            _clientRepository.Update(_client);

            MessageBox.Show("Profile updated successfully.");

            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}