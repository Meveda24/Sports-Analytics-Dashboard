using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using SportsAnalytics.MAUI.Services;
using SportsAnalytics.Models.DTOs;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SportsAnalytics.MAUI.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiService;
        public ObservableCollection<TeamDto> Teams { get; set; }

        private ISeries[] _series;
        public ISeries[] Series 
        { 
            get => _series; 
            set { _series = value; OnPropertyChanged(); } 
        }

        private ISeries[] _trendSeries;
        public ISeries[] TrendSeries 
        { 
            get => _trendSeries; 
            set { _trendSeries = value; OnPropertyChanged(); } 
        }

        private TeamDto _bestTeam;
        public TeamDto BestTeam 
        { 
            get => _bestTeam; 
            set { _bestTeam = value; OnPropertyChanged(); } 
        }

        private string _formStatus;
        public string FormStatus 
        { 
            get => _formStatus; 
            set { _formStatus = value; OnPropertyChanged(); } 
        }

        private TeamDto _stableTeam;
        public TeamDto StableTeam 
        { 
            get => _stableTeam; 
            set { _stableTeam = value; OnPropertyChanged(); } 
        }

        private string _formTrend;
        public string FormTrend 
        { 
            get => _formTrend; 
            set { _formTrend = value; OnPropertyChanged(); } 
        }

        private double _powerScore;
        public double PowerScore 
        { 
            get => _powerScore; 
            set { _powerScore = value; OnPropertyChanged(); } 
        }

        private string _aiComment;
        public string AiComment 
        { 
            get => _aiComment; 
            set { _aiComment = value; OnPropertyChanged(); } 
        }

        private TeamDto _selectedTeam1;
        public TeamDto SelectedTeam1 
        { 
            get => _selectedTeam1; 
            set { _selectedTeam1 = value; OnPropertyChanged(); OnPropertyChanged(nameof(CompareResult)); } 
        }

        private TeamDto _selectedTeam2;
        public TeamDto SelectedTeam2 
        { 
            get => _selectedTeam2; 
            set { _selectedTeam2 = value; OnPropertyChanged(); OnPropertyChanged(nameof(CompareResult)); } 
        }

        public string CompareResult =>
            (SelectedTeam1 != null && SelectedTeam2 != null)
                ? SelectedTeam1.WinRate > SelectedTeam2.WinRate
                    ? $"🏆 {SelectedTeam1.Name} has a higher Win Rate!"
                    : SelectedTeam2.WinRate > SelectedTeam1.WinRate
                        ? $"🏆 {SelectedTeam2.Name} has a higher Win Rate!"
                        : "Both teams have the same Win Rate."
                : "Select two teams to compare...";

        public DashboardViewModel()
        {
            _apiService = new ApiService();
            Teams = new ObservableCollection<TeamDto>();
            LoadData();
        }

        private async void LoadData()
        {
            var data = await _apiService.GetTeams();
            var best = await _apiService.GetBestTeam();

            Teams.Clear();
            foreach (var team in data)
                Teams.Add(team);

            BestTeam = best;

            // Prepare Chart Data
            Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = data.Select(t => t.WinRate).ToArray(),
                    Name = "Win Rate (%)",
                    Fill = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.Crimson)
                }
            };

            // Advanced Analysis Data
            if (best != null)
            {
                FormStatus = await _apiService.GetFormStatus(best.Id);
                var analytics = await _apiService.GetAnalytics(best.Id);
                if (analytics != null)
                {
                    FormTrend = analytics.FormComment;
                    PowerScore = analytics.PowerScore;
                }

                AiComment = await _apiService.GetAiComment(best.Id);

                var trendData = await _apiService.GetLast5Matches(best.Id);
                TrendSeries = new ISeries[]
                {
                    new LineSeries<int>
                    {
                        Values = trendData.ToArray(),
                        Name = $"{best.Name} Performance Trend",
                        Stroke = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.DeepSkyBlue) { StrokeThickness = 3 },
                        Fill = null,
                        GeometrySize = 10,
                        GeometryStroke = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SkiaSharp.SKColors.DeepSkyBlue) { StrokeThickness = 2 }
                    }
                };
            }

            StableTeam = await _apiService.GetMostStableTeam();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
