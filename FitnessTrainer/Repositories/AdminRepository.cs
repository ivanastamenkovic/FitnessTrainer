using FitnessTrainer.Helpers;
using FitnessTrainer.Models;

namespace FitnessTrainer.Repositories
{
    public class AdminRepository
    {
        private readonly string filePath = PathHelper.GetDataFile("admins.json");

        private List<Admin> admins;

        public AdminRepository()
        {
            admins = JsonHelper.ReadFromFile<Admin>(filePath) ?? new List<Admin>();
        }

        public List<Admin> GetAll() => admins;

        public void Add(Admin admin)
        {
            admin.Id = GenerateId();
            admins.Add(admin);
            Save();
        }

        public Admin GetByUsername(string username)
            => admins.FirstOrDefault(a => a.Username == username);


        private void Save()
            => JsonHelper.WriteToFile(filePath, admins);

        private int GenerateId()
            => IdGenerator.GenerateId(admins, a => a.Id);
    }
}
