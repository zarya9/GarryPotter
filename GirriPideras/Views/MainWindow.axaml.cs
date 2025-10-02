using Avalonia.Controls;
using Avalonia.Interactivity;
using GirriPideras.ViewModels;

namespace GirriPideras.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
            MainContentControl.Content = new HomeControl();
        }

        private void OnHomeClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new HomeControl(); }
        private void OnWizardsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new WizardsControl(); }
        private void OnAchievementsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new AchievementsControl(); }
        private void OnSpellsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new SpellsControl(); }
        private void OnRatingsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new RatingsControl(); }
        private void OnMissionsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new MissionsMapControl(); }
        private void OnMissionParticipantsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new MissionParticipantsControl(); }
        private void OnLoyaltiesClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new LoyaltiesControl(); }
        private void OnAnalyticsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new AnalyticsControl(); }
        private void OnPersonalProfileClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new PersonalProfileControl(); }
        private void OnSpecializedRatingsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new SpecializedRatingsControl(); }
        private void OnMissionsOperationsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new MissionsControl(); }
        private void OnReportsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new ReportsControl(); }
        private void OnAdminClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new AdminControl(); }
        private void OnSettingsClick(object? sender, RoutedEventArgs e) { MainContentControl.Content = new SettingsControl(); }
        private void OnExitClick(object? sender, RoutedEventArgs e) { Close(); }
    }
}