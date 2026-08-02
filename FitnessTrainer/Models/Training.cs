namespace FitnessTrainer.Models
{
    public class Training
    {
        public int Id { get; set; }

        public int TrainerId { get; set; }

        public int ClientId { get; set; }

        public List<TrainingExercise> TrainingExercises { get; set; }
            = new List<TrainingExercise>();

        public bool IsCompleted { get; set; }

        public DateTime? CompletedDate { get; set; }

        public int OverallRating { get; set; }

        public string OverallComment { get; set; }
    }
}
