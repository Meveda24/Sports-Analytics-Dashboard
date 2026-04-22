using SportsAnalytics.MAUI.ViewModels;

namespace SportsAnalytics.MAUI.Views
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();
            BindingContext = new DashboardViewModel();
        }
    }
}
