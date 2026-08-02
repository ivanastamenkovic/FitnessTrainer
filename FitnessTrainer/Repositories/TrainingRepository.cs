using FitnessTrainer.Helpers;
using FitnessTrainer.Models;

namespace FitnessTrainer.Repositories
{
    public class TrainingRepository
    {
        private readonly string filePath = PathHelper.GetDataFile("trainings.json");

        private List<Training> trainings;

        public TrainingRepository()
        {
            trainings = JsonHelper.ReadFromFile<Training>(filePath) ?? new List<Training>();
        }

        public List<Training> GetAll() => trainings;

        public void Add(Training training)
        {
            training.Id = GenerateId();
            trainings.Add(training);
            Save();
        }

        public List<Training> GetByTrainerId(int trainerId)
            => trainings.Where(t => t.TrainerId == trainerId).ToList();

        public List<Training> GetByClientId(int clientId)
            => trainings.Where(t => t.ClientId == clientId).ToList();

        public Training GetById(int id)
            => trainings.FirstOrDefault(t => t.Id == id);

        public void Update(Training training)
        {
            var existing = trainings.FirstOrDefault(t => t.Id == training.Id);

            if (existing == null)
                return;

            trainings[trainings.IndexOf(existing)] = training;
            Save();
        }

        public void Delete(int id)
        {
            var training = trainings.FirstOrDefault(t => t.Id == id);

            if (training != null)
            {
                trainings.Remove(training);
                Save();
            }
        }

        private void Save()
            => JsonHelper.WriteToFile(filePath, trainings);

        private int GenerateId()
            => IdGenerator.GenerateId(trainings, t => t.Id);
    }
}
