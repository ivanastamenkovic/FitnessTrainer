using FitnessTrainer.Helpers;
using FitnessTrainer.Models;

namespace FitnessTrainer.Repositories
{
    public class ClientRequestRepository
    {
        private readonly string filePath = PathHelper.GetDataFile("clientRequests.json");

        private List<ClientRequest> requests;

        private ClientRepository _clientRepository;

        public ClientRequestRepository()
        {
            _clientRepository = new ClientRepository();

            requests = JsonHelper.ReadFromFile<ClientRequest>(filePath) ?? new List<ClientRequest>();

            MapClients();
        }

        private void MapClients()
        {
            var clients = _clientRepository.GetAll();

            foreach (var r in requests)
            {
                r.Client = clients.FirstOrDefault(c => c.Id == r.ClientId);
            }
        }

        public List<ClientRequest> GetAll() => requests;

        public void Add(ClientRequest request)
        {
            request.Id = GenerateId();
            requests.Add(request);
            Save();
        }

        public List<ClientRequest> GetByTrainerId(int trainerId)
            => requests.Where(r => r.TrainerId == trainerId).ToList();

        public List<ClientRequest> GetByClientId(int clientId)
            => requests.Where(r => r.ClientId == clientId).ToList();

        public void Update(ClientRequest request)
        {
            var existing = requests
                .FirstOrDefault(r => r.Id == request.Id);

            if (existing != null)
            {
                int index = requests.IndexOf(existing);
                requests[index] = request;
                Save();
            }
        }
        private void Save()
            => JsonHelper.WriteToFile(filePath, requests);

        private int GenerateId()
            => IdGenerator.GenerateId(requests, r => r.Id);
    }
}
