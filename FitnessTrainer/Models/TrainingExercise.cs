using System.ComponentModel;
using System.Text.Json.Serialization;

namespace FitnessTrainer.Models
{
    public class TrainingExercise : INotifyPropertyChanged
    {
        public int ExerciseId { get; set; }

        private Exercise exercise;
        [JsonIgnore]
        public Exercise Exercise
        {
            get => exercise;
            set
            {
                if (exercise != value)
                {
                    exercise = value;
                    OnPropertyChanged(nameof(Exercise));
                }
            }
        }

        public int Repetitions { get; set; }

        public int Sets { get; set; }

        public int DurationMinutes { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}