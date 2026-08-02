using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using System.Collections.ObjectModel;

namespace FitnessTrainer.Repositories
{
    public class PropsRepository
    {
        private readonly string filePath = PathHelper.GetDataFile("props.json");

        private ObservableCollection<Prop> props;

        public PropsRepository()
        {
            var list = JsonHelper.ReadFromFile<Prop>(filePath) ?? new List<Prop>();
            props = new ObservableCollection<Prop>(list);
        }

        public ObservableCollection<Prop> GetAll() => props;

        public void Add(Prop item)
        {
            item.Id = GenerateId();
            props.Add(item);
            Save();
        }

        public void Update(Prop item)
        {
            var existing = props.FirstOrDefault(p => p.Id == item.Id);

            if (existing != null)
            {
                props[props.IndexOf(existing)] = item;
                Save();
            }
        }

        public void Delete(int id)
        {
            var item = props.FirstOrDefault(p => p.Id == id);
            if (item != null)
            {
                props.Remove(item);
                Save();
            }
        }

        private void Save()
            => JsonHelper.WriteToFile(filePath, props.ToList());

        private int GenerateId()
            => IdGenerator.GenerateId(props, p => p.Id);
    }
}
