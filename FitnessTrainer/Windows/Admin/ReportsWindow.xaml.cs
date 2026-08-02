using FitnessTrainer.Helpers;
using FitnessTrainer.Models;
using FitnessTrainer.Repositories;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace FitnessTrainer.Windows.Admin
{
    public class ReportRow
    {
        public string PeriodLabel { get; set; }

        public int TrainingsCount { get; set; }

        public decimal Earnings { get; set; }
    }

    public partial class ReportsWindow : Window
    {
        private readonly TrainingRepository _trainingRepository;

        private readonly List<Training> _completedTrainings;

        public ReportsWindow()
        {
            InitializeComponent();

            _trainingRepository = new TrainingRepository();

            _completedTrainings = _trainingRepository.GetAll()
                .Where(t => t.IsCompleted && t.CompletedDate.HasValue)
                .ToList();

            PeriodComboBox.ItemsSource = new List<string> { "Monthly", "Quarterly", "Yearly" };
            PeriodComboBox.SelectedIndex = 0;

            var years = _completedTrainings
                .Select(t => t.CompletedDate.Value.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();

            if (years.Count == 0)
                years.Add(DateTime.Now.Year);

            YearComboBox.ItemsSource = years;
            YearComboBox.SelectedIndex = 0;
        }

        private void Filters_Changed(object sender, SelectionChangedEventArgs e)
        {
            BuildReport();
        }

        private void BuildReport()
        {
            if (PeriodComboBox.SelectedItem == null || YearComboBox.SelectedItem == null)
                return;

            string period = PeriodComboBox.SelectedItem.ToString();
            int year = (int)YearComboBox.SelectedItem;

            var trainingsForYear = _completedTrainings
                .Where(t => t.CompletedDate.Value.Year == year)
                .ToList();

            List<ReportRow> rows;

            switch (period)
            {
                case "Monthly":
                    rows = BuildMonthly(trainingsForYear, year);
                    break;

                case "Quarterly":
                    rows = BuildQuarterly(trainingsForYear, year);
                    break;

                default:
                    rows = BuildYearly(trainingsForYear, year);
                    break;
            }

            ReportDataGrid.ItemsSource = rows;

            decimal total = rows.Sum(r => r.Earnings);
            TotalText.Text = $"Total for {year}: {total} RSD";
        }

        private List<ReportRow> BuildMonthly(List<Training> trainings, int year)
        {
            var result = new List<ReportRow>();

            for (int month = 1; month <= 12; month++)
            {
                int count = trainings.Count(t => t.CompletedDate.Value.Month == month);

                result.Add(new ReportRow
                {
                    PeriodLabel = new DateTime(year, month, 1).ToString("MMMM", CultureInfo.InvariantCulture),
                    TrainingsCount = count,
                    Earnings = count * AppConstants.TrainingPrice
                });
            }

            return result;
        }

        private List<ReportRow> BuildQuarterly(List<Training> trainings, int year)
        {
            var result = new List<ReportRow>();

            for (int quarter = 1; quarter <= 4; quarter++)
            {
                int startMonth = (quarter - 1) * 3 + 1;
                int endMonth = startMonth + 2;

                int count = trainings.Count(t =>
                    t.CompletedDate.Value.Month >= startMonth &&
                    t.CompletedDate.Value.Month <= endMonth);

                result.Add(new ReportRow
                {
                    PeriodLabel = $"Q{quarter} {year}",
                    TrainingsCount = count,
                    Earnings = count * AppConstants.TrainingPrice
                });
            }

            return result;
        }

        private List<ReportRow> BuildYearly(List<Training> trainings, int year)
        {
            int count = trainings.Count;

            return new List<ReportRow>
            {
                new ReportRow
                {
                    PeriodLabel = year.ToString(),
                    TrainingsCount = count,
                    Earnings = count * AppConstants.TrainingPrice
                }
            };
        }
    }
}
