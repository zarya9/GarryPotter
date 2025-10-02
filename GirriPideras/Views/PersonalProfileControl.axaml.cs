using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Avalonia.Media;
using Avalonia.Data.Converters;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Threading;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;

namespace GirriPideras.Views
{
    public partial class PersonalProfileControl : UserControl
    {
        private MainWindowViewModel? viewModel;
        private Wizard? currentWizard;

        public PersonalProfileControl()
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
                LoadCurrentWizard();
            }
        }

        private void LoadCurrentWizard()
        {
            if (viewModel?.CurrentWizard == null) return;

            currentWizard = viewModel.CurrentWizard;
            
            if (currentWizard != null)
            {
                UpdateProfileInfo();
                LoadRecentMissions();
                LoadPersonalRatingChart();
            }
        }

        private void UpdateProfileInfo()
        {
            if (currentWizard == null) return;

            var nameText = this.FindControl<TextBlock>("WizardName");
            var facultyText = this.FindControl<TextBlock>("WizardFaculty");
            var mentorText = this.FindControl<TextBlock>("WizardMentor");
            var ratingText = this.FindControl<TextBlock>("WizardRating");
            var achievementsText = this.FindControl<TextBlock>("WizardAchievements");
            var spellsText = this.FindControl<TextBlock>("WizardSpells");
            var rustyAccessText = this.FindControl<TextBlock>("RustyAccess");
            var darkMarkText = this.FindControl<TextBlock>("DarkMark");

            if (nameText != null)
                nameText.Text = $"{currentWizard.Fname} {currentWizard.Name}";
            
            if (facultyText != null)
            {
                facultyText.Text = currentWizard.Faculty?.Name ?? "Не указан";
                facultyText.Foreground = GetFacultyColor(currentWizard.Faculty?.ColorCode);
            }
            
            if (mentorText != null)
            {
                mentorText.Text = currentWizard.Mentor != null ? 
                    $"Наставник: {currentWizard.Mentor.Fname} {currentWizard.Mentor.Name}" : 
                    "Наставник: Не назначен";
            }
            
            if (ratingText != null)
                ratingText.Text = viewModel?.CalculateWizardRating(currentWizard).ToString() ?? "0";
            
            if (achievementsText != null)
                achievementsText.Text = currentWizard.WizardAchievmentWizards?.Count.ToString() ?? "0";
            
            if (spellsText != null)
                spellsText.Text = currentWizard.WizardSpells?.Count.ToString() ?? "0";
            
            if (rustyAccessText != null)
            {
                rustyAccessText.Text = currentWizard.RustyAccess == true ? "Да" : "Нет";
                rustyAccessText.Foreground = currentWizard.RustyAccess == true ? 
                    new SolidColorBrush(Color.FromRgb(76, 175, 80)) : 
                    new SolidColorBrush(Color.FromRgb(244, 67, 54));
            }
            
            if (darkMarkText != null)
            {
                darkMarkText.Text = currentWizard.DarkMark == true ? "Да" : "Нет";
                darkMarkText.Foreground = currentWizard.DarkMark == true ? 
                    new SolidColorBrush(Color.FromRgb(244, 67, 54)) : 
                    new SolidColorBrush(Color.FromRgb(76, 175, 80));
            }
        }

        private void LoadRecentMissions()
        {
            if (currentWizard == null || viewModel?.RustyMissions == null) return;

            var recentMissions = viewModel.RustyMissions
                .Where(m => m.MissionParticipants?.Any(mp => mp.WizardId == currentWizard.IdWizard) == true)
                .OrderByDescending(m => m.Date)
                .Take(5)
                .ToList();

            var missionsList = this.FindControl<ListBox>("RecentMissionsList");
            if (missionsList != null)
            {
                missionsList.ItemsSource = recentMissions;
            }
        }

        private void LoadPersonalRatingChart()
        {
            if (currentWizard == null) return;

            System.Diagnostics.Debug.WriteLine($"Loading personal rating chart for wizard {currentWizard.IdWizard}");
            var wizardRatings = viewModel?.Ratings?
                .Where(r => r.WizardId == currentWizard.IdWizard)
                .OrderBy(r => r.CalculatingAt)
                .ToList() ?? new List<Rating>();

            System.Diagnostics.Debug.WriteLine($"Found {wizardRatings.Count} ratings for wizard");

            List<ISeries> series;
            Axis[] xAxes;
            Axis[] yAxes;

            if (wizardRatings.Any())
            {
                var values = wizardRatings.Select(r => (double)(r.Rating1 ?? 0)).ToArray();
                var labels = wizardRatings.Select(r => r.CalculatingAt?.ToString("dd.MM") ?? "N/A").ToArray();

                System.Diagnostics.Debug.WriteLine($"Real data: {string.Join(", ", values)}");

                series = new List<ISeries>
                {
                    new LineSeries<double>
                    {
                        Values = values,
                        Name = "Рейтинг",
                        Stroke = new SolidColorPaint(SKColor.Parse("#FFD700"), 3),
                        Fill = null,
                        GeometryStroke = new SolidColorPaint(SKColor.Parse("#FFD700"), 2),
                        GeometrySize = 8
                    }
                };

                xAxes = new[]
                {
                    new Axis
                    {
                        Labels = labels,
                        TextSize = 12,
                        LabelsPaint = new SolidColorPaint(SKColors.White)
                    }
                };
            }
            else
            {
                var testValues = new double[] { 100, 120, 110, 140, 130, 150, 160 };
                var testLabels = new string[] { "01.01", "02.01", "03.01", "04.01", "05.01", "06.01", "07.01" };

                System.Diagnostics.Debug.WriteLine($"Using test data: {string.Join(", ", testValues)}");

                series = new List<ISeries>
                {
                    new LineSeries<double>
                    {
                        Values = testValues,
                        Name = "Рейтинг (тест)",
                        Stroke = new SolidColorPaint(SKColor.Parse("#FFD700"), 3),
                        Fill = null,
                        GeometryStroke = new SolidColorPaint(SKColor.Parse("#FFD700"), 2),
                        GeometrySize = 8
                    }
                };

                xAxes = new[]
                {
                    new Axis
                    {
                        Labels = testLabels,
                        TextSize = 12,
                        LabelsPaint = new SolidColorPaint(SKColors.White)
                    }
                };
            }

            yAxes = new[]
            {
                new Axis
                {
                    TextSize = 12,
                    LabelsPaint = new SolidColorPaint(SKColors.White)
                }
            };

            Dispatcher.UIThread.Post(() =>
            {
                var chart = this.FindControl<LiveChartsCore.SkiaSharpView.Avalonia.CartesianChart>("PersonalRatingChart");
                if (chart != null)
                {
                    chart.Series = series;
                    chart.XAxes = xAxes;
                    chart.YAxes = yAxes;
                    System.Diagnostics.Debug.WriteLine("Chart updated successfully");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Chart control not found!");
                }
            });
        }

        private IBrush GetFacultyColor(string? colorCode)
        {
            return colorCode switch
            {
                "Crimson" => new SolidColorBrush(Color.FromRgb(220, 20, 60)), 
                "DarkGreen" => new SolidColorBrush(Color.FromRgb(0, 100, 0)), 
                "DarkBlue" => new SolidColorBrush(Color.FromRgb(0, 0, 139)),
                "Gold" => new SolidColorBrush(Color.FromRgb(255, 215, 0)),
                _ => new SolidColorBrush(Color.FromRgb(245, 245, 220))
            };
        }

        private void OnEditProfileClick(object? sender, RoutedEventArgs e)
        {
            if (currentWizard != null)
            {
                var editWindow = new EditWizardWindow(currentWizard);
                var parentWindow = this.FindAncestorOfType<Window>();
                
                if (parentWindow != null)
                {
                    editWindow.ShowDialog(parentWindow);
                }
                else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
                {
                    editWindow.ShowDialog(desktop.MainWindow);
                }
                else
                {
                    editWindow.Show();
                }

                viewModel?.RefreshData();
                LoadCurrentWizard();
            }
        }
    }

}
