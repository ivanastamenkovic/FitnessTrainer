using System.ComponentModel;
using System.Text.Json.Serialization;

namespace FitnessTrainer.Models
{
    public class Exercise : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string name;
        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        private string description;
        public string Description
        {
            get => description;
            set
            {
                if (description != value)
                {
                    description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        private string videoUrl;
        public string VideoUrl
        {
            get => videoUrl;
            set
            {
                if (videoUrl != value)
                {
                    videoUrl = value;
                    OnPropertyChanged(nameof(VideoUrl));
                }
            }
        }

        private Equipment equipment;

        private Prop prop;

        public int? EquipmentId { get; set; }

        public int? PropId { get; set; }

        [JsonIgnore]
        public Equipment Equipment
        {
            get => equipment;
            set
            {
                if (equipment != value)
                {
                    equipment = value;
                    OnPropertyChanged(nameof(Equipment));
                }
            }
        }

        [JsonIgnore]
        public Prop Prop
        {
            get => prop;
            set
            {
                if (prop != value)
                {
                    prop = value;
                    OnPropertyChanged(nameof(Prop));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}