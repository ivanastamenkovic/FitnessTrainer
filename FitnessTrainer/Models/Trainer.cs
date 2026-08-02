using FitnessTrainer.Helpers;
using FitnessTrainer.Models.Enums;

namespace FitnessTrainer.Models
{
    public class Trainer : User
    {
        private string specialty;
        public string Specialty
        {
            get => specialty;
            set
            {
                if (specialty != value)
                {
                    specialty = value;
                    OnPropertyChanged(nameof(Specialty));
                }
            }
        }

        private TrainerLicense license;
        public TrainerLicense License
        {
            get => license;
            set
            {
                if (license != value)
                {
                    license = value;
                    OnPropertyChanged(nameof(License));
                    OnPropertyChanged(nameof(LicenseDisplay));
                }
            }
        }

        public string LicenseDisplay =>
            EnumHelper.GetDescription(License);

        private string biography;
        public string Biography
        {
            get => biography;
            set
            {
                if (biography != value)
                {
                    biography = value;
                    OnPropertyChanged(nameof(Biography));
                }
            }
        }

        public List<Rating> Ratings { get; set; } = new();

        public double AverageRating =>
            Ratings == null || !Ratings.Any(r => r.Type == RatingType.Trainer)
                ? 0
                : Ratings.Where(r => r.Type == RatingType.Trainer).Average(r => r.Score);
    }
}