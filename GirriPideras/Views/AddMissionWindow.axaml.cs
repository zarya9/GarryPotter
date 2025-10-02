using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Interactivity;
using Avalonia.Controls.ApplicationLifetimes;
using GirriPideras.Data;
using GirriPideras.ViewModels;

namespace GirriPideras.Views;

public partial class AddMissionWindow : Window
{
    private MainWindowViewModel? viewModel;
    private double clickX;
    private double clickY;
    
    private TextBlock? coordinatesText;
    private TextBox? startLocBox;
    private TextBox? endLocBox;
    private TextBox? titleBox;
    private DatePicker? datePicker;
    private CheckBox? successCheckBox;

    public AddMissionWindow(double x, double y)
    {
        InitializeComponent();
        clickX = x;
        clickY = y;
        
        coordinatesText = this.FindControl<TextBlock>("CoordinatesText");
        startLocBox = this.FindControl<TextBox>("StartLocBox");
        endLocBox = this.FindControl<TextBox>("EndLocBox");
        titleBox = this.FindControl<TextBox>("TitleBox");
        datePicker = this.FindControl<DatePicker>("DatePicker");
        successCheckBox = this.FindControl<CheckBox>("SuccessCheckBox");
        
        viewModel = new MainWindowViewModel();
        DataContext = viewModel;
        
        if (coordinatesText != null)
            coordinatesText.Text = $"X: {x:F0}, Y: {y:F0}";
        if (startLocBox != null)
            startLocBox.Text = $"Позиция {x:F0},{y:F0}";
        if (endLocBox != null)
            endLocBox.Text = "Не указано";
        if (titleBox != null)
            titleBox.Text = "Новая миссия";
        if (datePicker != null)
            datePicker.SelectedDate = DateTime.Today;
    }

    private void InitializeComponent()
    {
        Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (titleBox == null || string.IsNullOrWhiteSpace(titleBox.Text))
        {
            ShowValidationError("Название миссии не может быть пустым!");
            return;
        }

        try
        {
            var newMission = new RustyMission
            {
                Title = titleBox.Text,
                StartLoc = startLocBox?.Text ?? "",
                EndLoc = endLocBox?.Text ?? "",
                Date = DateOnly.FromDateTime((datePicker?.SelectedDate ?? DateTime.Today).DateTime),
                Success = successCheckBox?.IsChecked ?? false
            };

            App.DbContext.RustyMissions.Add(newMission);
            App.DbContext.SaveChanges();

            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && 
                desktop.MainWindow is MainWindow mainWindow)
            {
                var mainViewModel = mainWindow.DataContext as MainWindowViewModel;
                mainViewModel?.RefreshData();
            }

            Close();
        }
        catch (Exception ex)
        {
            ShowValidationError($"Ошибка сохранения: {ex.Message}");
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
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
            Background = new SolidColorBrush(Color.FromRgb(44, 24, 16)),
            Content = new StackPanel
            {
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        Margin = new Thickness(16),
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                        Foreground = new SolidColorBrush(Color.FromRgb(245, 245, 220))
                    },
                    new Button
                    {
                        Content = "OK",
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        Margin = new Thickness(10),
                        Background = new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                        Foreground = new SolidColorBrush(Colors.White)
                    }
                }
            }
        };

        var okButton = (Button)((StackPanel)errorWindow.Content).Children[1];
        okButton.Click += (s, e) => errorWindow.Close();

        errorWindow.ShowDialog(this);
    }
}
