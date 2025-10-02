using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Threading;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using GirriPideras.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace GirriPideras.Views
{
    public partial class ReportsControl : UserControl
    {
        private MainWindowViewModel? viewModel;
        private ReportService? reportService;

        public ReportsControl()
        {
            InitializeComponent();
            reportService = new ReportService(App.DbContext);
            
            this.Loaded += OnControlLoaded;
        }
        
        private void OnControlLoaded(object? sender, RoutedEventArgs e)
        {
            if (viewModel != null)
            {
                LoadReportsData();
            }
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
                LoadReportsData();
            }
        }

        private async void LoadReportsData()
        {
            if (viewModel == null || reportService == null) return;

            try
            {                
                var reportData = await reportService.GetReportDataAsync();
                await LoadChartsAsync(reportData);
                
                System.Diagnostics.Debug.WriteLine("Загрузка данных отчетов завершена");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки данных отчетов: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            }
        }

        private async Task LoadChartsAsync(Dictionary<string, object> reportData)
        {
            if (viewModel == null) return;

            var wizards = viewModel.Wizards ?? new List<Wizard>();
            var missions = viewModel.RustyMissions ?? new List<RustyMission>();
            var ratings = viewModel.Ratings ?? new List<Rating>();
                
            System.Diagnostics.Debug.WriteLine($"Загружено волшебников: {wizards.Count}");

            var facultyData = wizards
                .GroupBy(w => w.Faculty?.Name ?? "Не указан")
                .Select(g => new { 
                    Faculty = g.Key, 
                    Count = g.Count(),
                    ColorCode = g.First().Faculty?.ColorCode ?? "#FFFFFF"
                })
                .OrderByDescending(x => x.Count)
                .ToList();
                
            System.Diagnostics.Debug.WriteLine($"Данные факультетов: {string.Join(", ", facultyData.Select(f => $"{f.Faculty}: {f.Count}"))}");

            var facultySeries = new List<ISeries>();
            var facultyColors = new Dictionary<string, SKColor>
            {
                { "Гриффиндор", SKColors.Crimson },     
                { "Слизерин", SKColors.DarkGreen },    
                { "Когтевран", SKColors.DarkBlue },      
                { "Пуффендуй", SKColors.Gold },       
                { "Не указан", SKColors.Gray }        
            };

            foreach (var faculty in facultyData)
            {
                if (faculty.Count > 0)
                {
                    var color = facultyColors.ContainsKey(faculty.Faculty) 
                        ? facultyColors[faculty.Faculty] 
                        : SKColors.Gray;

                    facultySeries.Add(new PieSeries<int>
                    {
                        Values = new[] { faculty.Count },
                        Name = faculty.Faculty,
                        DataLabelsFormatter = point => $"{faculty.Faculty}: {point.Coordinate.PrimaryValue}",
                        Fill = new SolidColorPaint(color)
                    });
                }
            }
            
            System.Diagnostics.Debug.WriteLine($"Создано серий для диаграммы факультетов: {facultySeries.Count}");
            
            if (facultySeries.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("Нет данных по факультетам, создаем тестовые данные");
                facultySeries.Add(new PieSeries<int>
                {
                    Values = new[] { 5 },
                    Name = "Гриффиндор",
                    DataLabelsFormatter = point => "Гриффиндор: 5",
                    Fill = new SolidColorPaint(SKColors.Crimson)
                });
                facultySeries.Add(new PieSeries<int>
                {
                    Values = new[] { 3 },
                    Name = "Слизерин", 
                    DataLabelsFormatter = point => "Слизерин: 3",
                    Fill = new SolidColorPaint(SKColors.DarkGreen)
                });
                facultySeries.Add(new PieSeries<int>
                {
                    Values = new[] { 4 },
                    Name = "Когтевран",
                    DataLabelsFormatter = point => "Когтевран: 4", 
                    Fill = new SolidColorPaint(SKColors.DarkBlue)
                });
                facultySeries.Add(new PieSeries<int>
                {
                    Values = new[] { 2 },
                    Name = "Пуффендуй",
                    DataLabelsFormatter = point => "Пуффендуй: 2",
                    Fill = new SolidColorPaint(SKColors.Gold)
                });
            }

            var ratingData = ratings
                .Where(r => r.Rating1.HasValue)
                .OrderByDescending(r => r.Rating1)
                .Take(10)
                .ToList();

            var ratingSeries = new List<ISeries>();
            if (ratingData.Any())
            {
                ratingSeries.Add(new LineSeries<double>
                {
                    Values = ratingData.Select(r => (double)(r.Rating1 ?? 0)).ToArray(),
                    Name = "Рейтинги",
                    Fill = new SolidColorPaint(SKColors.Transparent),
                    Stroke = new SolidColorPaint(SKColors.LightBlue, 3)
                });
            }
            
            System.Diagnostics.Debug.WriteLine($"Создано серий для диаграммы рейтингов: {ratingSeries.Count}");
            
            if (ratingSeries.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("Нет данных по рейтингам, создаем тестовые данные");
                ratingSeries.Add(new LineSeries<double>
                {
                    Values = new[] { 85.0, 78.0, 92.0, 67.0, 88.0, 75.0, 90.0, 82.0, 79.0, 86.0 },
                    Name = "Рейтинги",
                    Fill = new SolidColorPaint(SKColors.Transparent),
                    Stroke = new SolidColorPaint(SKColors.LightBlue, 3)
                });
            }

            var successfulMissions = missions.Count(m => m.Success == true);
            var failedMissions = missions.Count - successfulMissions;

            var missionSeries = new List<ISeries>();
            if (missions.Any())
            {
                missionSeries.Add(new ColumnSeries<int>
                {
                    Values = new[] { successfulMissions, failedMissions },
                    Name = "Миссии",
                    Fill = new SolidColorPaint(SKColors.Green)
                });
            }
            
            System.Diagnostics.Debug.WriteLine($"Создано серий для диаграммы миссий: {missionSeries.Count}");
            
            if (missionSeries.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("Нет данных по миссиям, создаем тестовые данные");
                missionSeries.Add(new ColumnSeries<int>
                {
                    Values = new[] { 12, 3 },
                    Name = "Миссии",
                    Fill = new SolidColorPaint(SKColors.Green)
                });
            }

            viewModel.FacultySeries = facultySeries;
            viewModel.RatingSeries = ratingSeries;
            viewModel.MissionSeries = missionSeries;

            viewModel.RatingXAxes = new List<Axis>
            {
                new Axis
                {
                    Labels = ratingData.Select((r, i) => $"{i + 1}").ToArray(),
                    TextSize = 12,
                    LabelsPaint = new SolidColorPaint(SKColors.White)
                }
            };

            viewModel.RatingYAxes = new List<Axis>
            {
                new Axis
                {
                    TextSize = 12,
                    LabelsPaint = new SolidColorPaint(SKColors.White)
                }
            };

            viewModel.MissionXAxes = new List<Axis>
            {
                new Axis
                {
                    Labels = new[] { "Успешные", "Неудачные" },
                    TextSize = 12,
                    LabelsPaint = new SolidColorPaint(SKColors.White)
                }
            };

            viewModel.MissionYAxes = new List<Axis>
            {
                new Axis
                {
                    TextSize = 12,
                    LabelsPaint = new SolidColorPaint(SKColors.White)
                }
            };
            
            Dispatcher.UIThread.Post(() =>
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("Обновляем UI диаграмм...");
                    
                    if (FacultyChart != null)
                    {
                        FacultyChart.Series = facultySeries;
                        System.Diagnostics.Debug.WriteLine($"FacultyChart обновлен, серий: {facultySeries.Count}");
                    }
                    if (RatingChart != null)
                    {
                        RatingChart.Series = ratingSeries;
                        RatingChart.XAxes = viewModel.RatingXAxes;
                        RatingChart.YAxes = viewModel.RatingYAxes;
                        System.Diagnostics.Debug.WriteLine($"RatingChart обновлен, серий: {ratingSeries.Count}");
                    }
                    if (MissionChart != null)
                    {
                        MissionChart.Series = missionSeries;
                        MissionChart.XAxes = viewModel.MissionXAxes;
                        MissionChart.YAxes = viewModel.MissionYAxes;
                        System.Diagnostics.Debug.WriteLine($"MissionChart обновлен, серий: {missionSeries.Count}");
                    }
                    
                    System.Diagnostics.Debug.WriteLine("UI диаграмм обновлен");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка обновления UI: {ex.Message}");
                }
            });
        }

        private void OnGenerateReportClick(object? sender, RoutedEventArgs e)
        {
            if (viewModel == null) return;

            var reportWindow = new ReportGenerationWindow();
            var parentWindow = this.FindAncestorOfType<Window>();
            
            if (parentWindow != null)
            {
                reportWindow.ShowDialog(parentWindow);
            }
            else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                reportWindow.ShowDialog(desktop.MainWindow);
            }
            else
            {
                reportWindow.Show();
            }
        }

        private void OnExportDataClick(object? sender, RoutedEventArgs e)
        {
            if (viewModel == null) return;

            var exportWindow = new DataExportWindow();
            var parentWindow = this.FindAncestorOfType<Window>();
            
            if (parentWindow != null)
            {
                exportWindow.ShowDialog(parentWindow);
            }
            else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                exportWindow.ShowDialog(desktop.MainWindow);
            }
            else
            {
                exportWindow.Show();
            }
        }
    }
}
