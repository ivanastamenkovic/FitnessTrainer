namespace FitnessTrainer.Models
{
    public class Client : User
    {
        private double height;
        public double Height
        {
            get => height;
            set
            {
                if (height != value)
                {
                    height = value;
                    OnPropertyChanged(nameof(Height));
                }
            }
        }

        private double weight;
        public double Weight
        {
            get => weight;
            set
            {
                if (weight != value)
                {
                    weight = value;
                    OnPropertyChanged(nameof(Weight));
                }
            }
        }

        private double waist;
        public double Waist
        {
            get => waist;
            set
            {
                if (waist != value)
                {
                    waist = value;
                    OnPropertyChanged(nameof(Waist));
                }
            }
        }

        private double chest;
        public double Chest
        {
            get => chest;
            set
            {
                if (chest != value)
                {
                    chest = value;
                    OnPropertyChanged(nameof(Chest));
                }
            }
        }

        private double hips;
        public double Hips
        {
            get => hips;
            set
            {
                if (hips != value)
                {
                    hips = value;
                    OnPropertyChanged(nameof(Hips));
                }
            }
        }

        private double arm;
        public double Arm
        {
            get => arm;
            set
            {
                if (arm != value)
                {
                    arm = value;
                    OnPropertyChanged(nameof(Arm));
                }
            }
        }

        private double thigh;
        public double Thigh
        {
            get => thigh;
            set
            {
                if (thigh != value)
                {
                    thigh = value;
                    OnPropertyChanged(nameof(Thigh));
                }
            }
        }

        private string healthIssues;
        public string HealthIssues
        {
            get => healthIssues;
            set
            {
                if (healthIssues != value)
                {
                    healthIssues = value;
                    OnPropertyChanged(nameof(HealthIssues));
                }
            }
        }

        private int trainingsPerWeek;
        public int TrainingsPerWeek
        {
            get => trainingsPerWeek;
            set
            {
                if (trainingsPerWeek != value)
                {
                    trainingsPerWeek = value;
                    OnPropertyChanged(nameof(TrainingsPerWeek));
                }
            }
        }

        private bool gymTraining;
        public bool GymTraining
        {
            get => gymTraining;
            set
            {
                if (gymTraining != value)
                {
                    gymTraining = value;
                    OnPropertyChanged(nameof(GymTraining));
                }
            }
        }

        public List<int> HomePropIds { get; set; }
            = new List<int>();
    }
}