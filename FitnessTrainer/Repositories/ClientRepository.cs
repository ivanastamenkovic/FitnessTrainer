using FitnessTrainer.Helpers;
using FitnessTrainer.Models;

namespace FitnessTrainer.Repositories
{
    public class ClientRepository
    {
        private readonly string filePath = PathHelper.GetDataFile("clients.json");

        private List<Client> clients;

        public ClientRepository()
        {
            clients = JsonHelper.ReadFromFile<Client>(filePath) ?? new List<Client>();
        }

        public List<Client> GetAll() => clients;

        public void Add(Client client)
        {
            client.Id = GenerateId();
            clients.Add(client);
            Save();
        }

        public bool Register(string username, string password)
        {
            bool exists = clients.Any(c =>
                c.Username.ToLower() == username.ToLower());

            if (exists)
                return false;

            Client client = new Client
            {
                Username = username,
                Password = password,

                Name = "",
                Surname = "",
                HealthIssues = "",

                DateOfBirth = DateTime.Now,

                Height = 0,
                Weight = 0,

                TrainingsPerWeek = 0,
                GymTraining = false
            };

            Add(client);

            return true;
        }

        public Client GetByUsername(string username)
            => clients.FirstOrDefault(c => c.Username == username);

        public void Update(Client client)
        {
            var existing = clients.FirstOrDefault(c => c.Id == client.Id);

            if (existing == null)
                return;

            clients[clients.IndexOf(existing)] = client;
            Save();
        }

        private void Save()
            => JsonHelper.WriteToFile(filePath, clients);

        private int GenerateId()
            => IdGenerator.GenerateId(clients, c => c.Id);
    }
}
