using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Controls.ApplicationLifetimes;
using GirriPideras.Data;
using GirriPideras.ViewModels;

namespace GirriPideras.Views;

public partial class EditAchievementWindow : Window
{
    private Achievment? selectedAchievement;
    private MainWindowViewModel? viewModel;

    public EditAchievementWindow(Achievment? achievement = null)
    {
        InitializeComponent();
        selectedAchievement = achievement;
        
        viewModel = new MainWindowViewModel();
        viewModel.RefreshData();
        DataContext = viewModel;
        
        if (achievement != null)
        {
            Title = "Редактировать достижение";
            LoadAchievementData(achievement);
        }
        else
        {
            Title = "Добавить достижение";
        }
    }

    private void LoadAchievementData(Achievment achievement)
    {
        NameBox.Text = achievement.Name ?? "";
        PointsBox.Text = achievement.Points?.ToString() ?? "";
        
        if (achievement.Categoryid.HasValue)
        {
            var category = viewModel?.AchievCats?.FirstOrDefault(c => c.IdAc == achievement.Categoryid.Value);
            if (category != null)
            {
                CategoryBox.SelectedItem = category;
            }
        }
    }

    private void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            ShowValidationError("Поле 'Название достижения' не может быть пустым!");
            return;
        }

        if (!int.TryParse(PointsBox.Text, out int points) || points < 0)
        {
            ShowValidationError("Поле 'Очки' должно содержать корректное числовое значение!");
            return;
        }

        try
        {
            if (selectedAchievement == null)
            {
                var newAchievement = new Achievment
                {
                    Name = NameBox.Text,
                    Points = points,
                    Categoryid = (CategoryBox.SelectedItem as AchievCat)?.IdAc
                };
                
                App.DbContext.Achievments.Add(newAchievement);
            }
            else
            {
                var achievementDb = App.DbContext.Achievments.FirstOrDefault(x => x.IdAchievment == selectedAchievement.IdAchievment);
                if (achievementDb != null)
                {
                    achievementDb.Name = NameBox.Text;
                    achievementDb.Points = points;
                    achievementDb.Categoryid = (CategoryBox.SelectedItem as AchievCat)?.IdAc;
                }
            }
            
            App.DbContext.SaveChanges();
            viewModel?.RefreshData();
            
            var mainWindow = Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop ? desktop.MainWindow : null;
            if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
            {
                mainViewModel.RefreshData();
            }
            
            Close();
        }
        catch (Exception ex)
        {
            ShowValidationError($"Ошибка сохранения: {ex.Message}");
        }
    }

    private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void ShowValidationError(string message)
    {
        var errorWindow = new Window
        {
            Title = "Ошибка валидации",
            Width = 300,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Avalonia.Media.Brushes.DarkSlateGray,
            Content = new StackPanel
            {
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        Margin = new Thickness(20),
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                        Foreground = Avalonia.Media.Brushes.Beige
                    },
                    new Button
                    {
                        Content = "OK",
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        Margin = new Thickness(10),
                        Background = Avalonia.Media.Brushes.Green,
                        Foreground = Avalonia.Media.Brushes.White
                    }
                }
            }
        };

        var okButton = (Button)((StackPanel)errorWindow.Content).Children[1];
        okButton.Click += (s, e) => errorWindow.Close();

        errorWindow.ShowDialog(this);
    }
}