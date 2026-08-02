using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;

namespace FitnessTrainer.Windows.Trainer
{
    public partial class AddExerciseWindow : Window
    {
        private readonly ExerciseRepository _exerciseRepository;
        private readonly EquipmentRepository _equipmentRepository;
        private readonly PropsRepository _propsRepository;

        public AddExerciseWindow(ExerciseRepository exerciseRepository,
            EquipmentRepository equipmentRepository, PropsRepository propsRepository)
        {
            InitializeComponent();

            _exerciseRepository = exerciseRepository;
            _equipmentRepository = equipmentRepository;
            _propsRepository = propsRepository;

            var equipmentList = _equipmentRepository.GetAll();
            var propList = _propsRepository.GetAll();

            equipmentList.Insert(0, new Equipment { Id = 0, Name = "" });
            propList.Insert(0, new Prop { Id = 0, Name = "" });

            EquipmentComboBox.ItemsSource = equipmentList;
            PropComboBox.ItemsSource = propList;

            EquipmentComboBox.DisplayMemberPath = "Name";
            PropComboBox.DisplayMemberPath = "Name";

            EquipmentComboBox.SelectedIndex = 0;
            PropComboBox.SelectedIndex = 0;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Exercise name is required.");
                return;
            }

            var selectedEquipment = (Equipment)EquipmentComboBox.SelectedItem;
            var selectedProp = (Prop)PropComboBox.SelectedItem;

            var exercise = new Exercise
            {
                Name = NameTextBox.Text,
                Description = DescriptionTextBox.Text,
                VideoUrl = VideoUrlTextBox.Text,

                Equipment = selectedEquipment?.Id == 0 ? null : selectedEquipment,
                Prop = selectedProp?.Id == 0 ? null : selectedProp
            };

            _exerciseRepository.Add(exercise);

            MessageBox.Show("Exercise added successfully!");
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