using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Controls.ApplicationLifetimes;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using Rating = GirriPideras.Data.Rating;

namespace GirriPideras.Views;

public partial class EditRatingWindow : Window
{
    private Rating? selectedRating;
    private MainWindowViewModel? viewModel;

    public EditRatingWindow(Rating? rating = null)
    {
        InitializeComponent();
        selectedRating = rating;
        
        viewModel = new MainWindowViewModel();
        viewModel.RefreshData();
        DataContext = viewModel;
        
        if (rating != null)
        {
            Title = "Редактировать рейтинг";
            LoadRatingData(rating);
        }
        else
        {
            Title = "Добавить рейтинг";
            DateBox.SelectedDate = new DateTimeOffset(DateTime.Today);
        }
    }

    private void LoadRatingData(Rating rating)
    {
        if (rating.WizardId.HasValue)
        {
            var wizard = viewModel?.Wizards?.FirstOrDefault(w => w.IdWizard == rating.WizardId.Value);
            if (wizard != null)
            {
                WizardBox.SelectedItem = wizard;
            }
        }
        
        RatingBox.Text = rating.Rating1?.ToString() ?? "";
        
        ReasonBox.Text = rating.Reason ?? "";
        
        if (rating.CalculatingAt.HasValue)
        {
            DateBox.SelectedDate = new DateTimeOffset(rating.CalculatingAt.Value.ToDateTime(TimeOnly.MinValue));
        }
        else
        {
            DateBox.SelectedDate = new DateTimeOffset(DateTime.Today);
        }
    }

    private void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (WizardBox.SelectedItem == null)
        {
            ShowValidationError("Выберите волшебника!");
            return;
        }

        if (string.IsNullOrWhiteSpace(RatingBox.Text))
        {
            ShowValidationError("Поле 'Рейтинг' не может быть пустым!");
            return;
        }

        if (!int.TryParse(RatingBox.Text, out int ratingValue) || ratingValue < 0)
        {
            ShowValidationError("Поле 'Рейтинг' должно содержать корректное числовое значение!");
            return;
        }

        if (string.IsNullOrWhiteSpace(ReasonBox.Text))
        {
            ShowValidationError("Поле 'Причина' не может быть пустым!");
            return;
        }

        if (DateBox.SelectedDate == null)
        {
            ShowValidationError("Выберите дату расчета!");
            return;
        }

        try
        {
            if (selectedRating == null)
            {
                var newRating = new Rating
                {
                    WizardId = (WizardBox.SelectedItem as Wizard)?.IdWizard,
                    Rating1 = ratingValue,
                    Reason = ReasonBox.Text,
                    CalculatingAt = DateOnly.FromDateTime(DateBox.SelectedDate.Value.DateTime)
                };
                
                App.DbContext.Ratings.Add(newRating);
            }
            else
            {
                var ratingDb = App.DbContext.Ratings.FirstOrDefault(x => x.IdRating == selectedRating.IdRating);
                if (ratingDb != null)
                {
                    ratingDb.WizardId = (WizardBox.SelectedItem as Wizard)?.IdWizard;
                    ratingDb.Rating1 = ratingValue;
                    ratingDb.Reason = ReasonBox.Text;
                    ratingDb.CalculatingAt = DateOnly.FromDateTime(DateBox.SelectedDate.Value.DateTime);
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
