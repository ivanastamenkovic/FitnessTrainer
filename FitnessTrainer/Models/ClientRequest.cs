using FitnessTrainer.Models.Enums;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace FitnessTrainer.Models
{
    public class ClientRequest : INotifyPropertyChanged
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public int TrainerId { get; set; }

        private Client client;
        [JsonIgnore]
        public Client Client
        {
            get => client;
            set
            {
                if (client != value)
                {
                    client = value;
                    OnPropertyChanged(nameof(Client));
                }
            }
        }

        private RequestStatus status;
        public RequestStatus Status
        {
            get => status;
            set
            {
                if (status != value)
                {
                    status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }

        public DateTime RequestDate { get; set; }

        public int TrainingsPerWeek { get; set; }

        public bool GymTraining { get; set; }

        public List<Prop> AvailableProps { get; set; }
            = new List<Prop>();

        public string Location => GymTraining ? "Gym" : "Home";

        public string PropsDisplay =>
            GymTraining ? "/" : (AvailableProps != null && AvailableProps.Any() ? string.Join(", ", AvailableProps.Select(p => p.Name)) : "/");

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}