using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Windows;

namespace FitnessTrainer.Windows.Trainer
{
    public partial class EditExerciseWindow : Window
    {
        private readonly Exercise _exercise;

        private readonly ExerciseRepository _exerciseRepository;
        private readonly EquipmentRepository _equipmentRepository;
        private readonly PropsRepository _propsRepository;

        public EditExerciseWindow(Exercise exercise, ExerciseRepository exerciseRepository,
            EquipmentRepository equipmentRepository, PropsRepository propsRepository)
        {
            InitializeComponent();

            _exercise = exercise;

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

            NameTextBox.Text = exercise.Name;
            DescriptionTextBox.Text = exercise.Description;
            VideoUrlTextBox.Text = exercise.VideoUrl;

            EquipmentComboBox.SelectedItem = equipmentList.FirstOrDefault(x => x.Id == (exercise.Equipment?.Id ?? 0));
            PropComboBox.SelectedItem = propList.FirstOrDefault(x => x.Id == (exercise.Prop?.Id ?? 0));
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Exercise name is required.");
                return;
            }

            _exercise.Name = NameTextBox.Text;
            _exercise.Description = DescriptionTextBox.Text;
            _exercise.VideoUrl = VideoUrlTextBox.Text;

            var selectedEquipment = (Equipment)EquipmentComboBox.SelectedItem;
            var selectedProp = (Prop)PropComboBox.SelectedItem;

            _exercise.Equipment = selectedEquipment?.Id == 0 ? null : selectedEquipment;
            _exercise.Prop = selectedProp?.Id == 0 ? null : selectedProp;

            _exerciseRepository.Update(_exercise);

            MessageBox.Show("Exercise updated successfully!");
            Close();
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