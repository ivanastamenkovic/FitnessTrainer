using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using System.Collections.ObjectModel;

namespace FitnessTrainer.Repositories
{
    public class TrainerRepository
    {
        private readonly string filePath = PathHelper.GetDataFile("trainers.json");

        private ObservableCollection<Trainer> trainers;

        public TrainerRepository()
        {
            var list = JsonHelper.ReadFromFile<Trainer>(filePath) ?? new List<Trainer>();
            trainers = new ObservableCollection<Trainer>(list);
        }

        public ObservableCollection<Trainer> GetAll() => trainers;

        public void Add(Trainer trainer)
        {
            trainer.Id = GenerateId();
            trainers.Add(trainer);
            Save();
        }

        public Trainer GetByUsername(string username)
            => trainers.FirstOrDefault(t => t.Username == username);


        public void Update(Trainer trainer)
        {
            var existing = trainers.FirstOrDefault(t => t.Id == trainer.Id);

            if (existing != null)
            {
                int index = trainers.IndexOf(existing);
                trainers[index] = trainer;
                Save();
            }
        }

        public void Delete(int id)
        {
            var trainer = trainers.FirstOrDefault(t => t.Id == id);

            if (trainer != null)
            {
                trainers.Remove(trainer);
                Save();
            }
        }

        public void AddRatings(int trainerId, IEnumerable<Rating> ratings)
        {
            var trainer = trainers.FirstOrDefault(t => t.Id == trainerId);

            if (trainer == null)
                return;

            if (trainer.Ratings == null)
                trainer.Ratings = new List<Rating>();

            trainer.Ratings.AddRange(ratings);

            Save();
        }

        private void Save()
            => JsonHelper.WriteToFile(filePath, trainers.ToList());

        private int GenerateId()
            => IdGenerator.GenerateId(trainers, t => t.Id);
    }
}