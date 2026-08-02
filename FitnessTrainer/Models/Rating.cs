using FitnessTrainer.Models.Enums;

namespace FitnessTrainer.Models
{
    public class Rating
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public int TrainerId { get; set; }

        public int TrainingId { get; set; }

        public int ExerciseId { get; set; }

        public RatingType Type { get; set; }

        public int Score { get; set; }

        public string Comment { get; set; }

        public DateTime Date { get; set; }
    }
}
