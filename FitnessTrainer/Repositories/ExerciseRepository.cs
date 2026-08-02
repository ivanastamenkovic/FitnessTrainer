using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using System.Collections.ObjectModel;

namespace FitnessTrainer.Repositories
{
    public class ExerciseRepository
    {
        private readonly string exerciseFilePath = PathHelper.GetDataFile("exercises.json");
        private readonly string equipmentFilePath = PathHelper.GetDataFile("equipment.json");
        private readonly string propFilePath = PathHelper.GetDataFile("props.json");

        private ObservableCollection<Exercise> exercises;
        private ObservableCollection<Equipment> equipments;
        private ObservableCollection<Prop> props;

        public ExerciseRepository()
        {
            exercises = new ObservableCollection<Exercise>(
                JsonHelper.ReadFromFile<Exercise>(exerciseFilePath)
                ?? new List<Exercise>());

            equipments = new ObservableCollection<Equipment>(
                JsonHelper.ReadFromFile<Equipment>(equipmentFilePath)
                ?? new List<Equipment>());

            props = new ObservableCollection<Prop>(
                JsonHelper.ReadFromFile<Prop>(propFilePath)
                ?? new List<Prop>());

            MapData();
        }

        private void MapData()
        {
            foreach (var ex in exercises)
            {
                ex.Equipment = equipments.FirstOrDefault(e => e.Id == ex.EquipmentId);
                ex.Prop = props.FirstOrDefault(p => p.Id == ex.PropId);
            }
        }

        public ObservableCollection<Exercise> GetAll()
        {
            MapData();
            return exercises;
        }

        public void Add(Exercise exercise)
        {
            exercise.Id = GenerateId();

            exercise.EquipmentId = exercise.Equipment?.Id ?? 0;
            exercise.PropId = exercise.Prop?.Id ?? 0;

            exercises.Add(exercise);

            Save();
        }

        public void Update(Exercise exercise)
        {
            var existing = exercises.FirstOrDefault(t => t.Id == exercise.Id);

            if (existing != null)
            {
                exercise.EquipmentId = exercise.Equipment?.Id ?? 0;
                exercise.PropId = exercise.Prop?.Id ?? 0;

                int index = exercises.IndexOf(existing);
                exercises[index] = exercise;

                Save();
            }
        }

        public void Delete(int id)
        {
            var exercise = exercises.FirstOrDefault(e => e.Id == id);

            if (exercise != null)
            {
                exercises.Remove(exercise);
                Save();
            }
        }

        private void Save()
            => JsonHelper.WriteToFile(exerciseFilePath, exercises.ToList());

        private int GenerateId()
            => IdGenerator.GenerateId(exercises, ex => ex.Id);
    }
}
