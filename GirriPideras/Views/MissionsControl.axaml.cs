using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using GirriPideras.Views.DataModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GirriPideras.Views
{
    public partial class MissionsControl : UserControl
    {
        private MainWindowViewModel? viewModel;

        public MissionsControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            viewModel = DataContext as MainWindowViewModel;
            
            if (viewModel != null)
            {
                LoadMissionsData();
            }
        }

        private void LoadMissionsData()
        {
            LoadMissions();
            LoadDuelsAndTournaments();
        }

        private void LoadMissions()
        {
            if (viewModel?.RustyMissions == null) return;

            var missions = viewModel.RustyMissions
                .OrderByDescending(m => m.Date)
                .Take(20)
                .ToList();

            var missionsList = this.FindControl<ListBox>("MissionsList");
            if (missionsList != null)
            {
                missionsList.ItemsSource = missions;
            }
        }

        private void LoadDuelsAndTournaments()
        {
            var duelsAndTournaments = new List<DuelTournamentItem>
            {
                new DuelTournamentItem { Title = "Дуэль: Гарри vs Драко", Participants = "Гарри Поттер vs Драко Малфой", Date = DateTime.Today.AddDays(-1), Type = "⚔️" },
                new DuelTournamentItem { Title = "Турнир Трех Волшебников", Participants = "Гарри, Седрик, Виктор, Флер", Date = DateTime.Today.AddDays(-5), Type = "🏆" },
                new DuelTournamentItem { Title = "Дуэль: Гермиона vs Панси", Participants = "Гермиона Грейнджер vs Панси Паркинсон", Date = DateTime.Today.AddDays(-3), Type = "⚔️" },
                new DuelTournamentItem { Title = "Турнир по квиддичу", Participants = "Гриффиндор vs Слизерин", Date = DateTime.Today.AddDays(-7), Type = "🏆" },
                new DuelTournamentItem { Title = "Дуэль: Рон vs Крэбб", Participants = "Рон Уизли vs Винсент Крэбб", Date = DateTime.Today.AddDays(-2), Type = "⚔️" }
            };

            var duelsList = this.FindControl<ListBox>("DuelsList");
            if (duelsList != null)
            {
                duelsList.ItemsSource = duelsAndTournaments;
            }
        }


        private void OnAddDuelClick(object? sender, RoutedEventArgs e)
        {
            var addDuelWindow = new AddDuelWindow();
            var parentWindow = this.FindAncestorOfType<Window>();
            
            if (parentWindow != null)
            {
                addDuelWindow.ShowDialog(parentWindow);
            }
            else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                addDuelWindow.ShowDialog(desktop.MainWindow);
            }
            else
            {
                addDuelWindow.Show();
            }

            LoadDuelsAndTournaments();
        }

        private void OnAddTournamentClick(object? sender, RoutedEventArgs e)
        {
            var addTournamentWindow = new AddTournamentWindow();
            var parentWindow = this.FindAncestorOfType<Window>();
            
            if (parentWindow != null)
            {
                addTournamentWindow.ShowDialog(parentWindow);
            }
            else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                addTournamentWindow.ShowDialog(desktop.MainWindow);
            }
            else
            {
                addTournamentWindow.Show();
            }

            LoadDuelsAndTournaments();
        }
    }

}