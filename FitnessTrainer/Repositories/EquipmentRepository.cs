using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using System.Collections.ObjectModel;

namespace FitnessTrainer.Repositories
{
    public class EquipmentRepository
    {
        private readonly string filePath = PathHelper.GetDataFile("equipment.json");

        private ObservableCollection<Equipment> equipment;

        public EquipmentRepository()
        {
            var list = JsonHelper.ReadFromFile<Equipment>(filePath) ?? new List<Equipment>();
            equipment = new ObservableCollection<Equipment>(list);
        }

        public ObservableCollection<Equipment> GetAll() => equipment;

        public void Add(Equipment item)
        {
            item.Id = GenerateId();
            equipment.Add(item);
            Save();
        }

        public void Update(Equipment item)
        {
            var existing = equipment.FirstOrDefault(e => e.Id == item.Id);

            if (existing == null)
                return;

            var index = equipment.IndexOf(existing);
            equipment[index] = item;

            Save();
        }

        public void Delete(int id)
        {
            var item = equipment.FirstOrDefault(e => e.Id == id);
            if (item != null)
            {
                equipment.Remove(item);
                Save();
            }
        }

        private void Save()
            => JsonHelper.WriteToFile(filePath, equipment.ToList());

        private int GenerateId()
            => IdGenerator.GenerateId(equipment, e => e.Id);
    }
}
