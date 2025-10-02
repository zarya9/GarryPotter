using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia.Controls.ApplicationLifetimes;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using System;
using System.Linq;

namespace GirriPideras.Views
{
    public partial class AddDuelWindow : Window
    {
        private MainWindowViewModel? viewModel;

        public AddDuelWindow()
        {
            InitializeComponent();
            viewModel = new MainWindowViewModel();
            viewModel.RefreshData();
            DataContext = viewModel;
        }

        private void InitializeComponent()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        private void RefreshMainWindowData()
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var mainWindow = desktop.MainWindow as MainWindow;
                var mainViewModel = mainWindow?.DataContext as MainWindowViewModel;
                mainViewModel?.RefreshData();
            }
        }

        private void Save_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                var titleBox = this.FindControl<TextBox>("TitleBox");
                var participant1Box = this.FindControl<ComboBox>("Participant1Box");
                var participant2Box = this.FindControl<ComboBox>("Participant2Box");
                var datePicker = this.FindControl<DatePicker>("DatePicker");

                if (string.IsNullOrWhiteSpace(titleBox?.Text))
                {
                    ShowValidationError("Введите название дуэли!");
                    return;
                }

                if (participant1Box?.SelectedItem is not Wizard participant1)
                {
                    ShowValidationError("Выберите первого участника!");
                    return;
                }

                if (participant2Box?.SelectedItem is not Wizard participant2)
                {
                    ShowValidationError("Выберите второго участника!");
                    return;
                }

                if (participant1.IdWizard == participant2.IdWizard)
                {
                    ShowValidationError("Участники не могут быть одинаковыми!");
                    return;
                }

                var duel = new RustyMission
                {
                    Title = titleBox.Text,
                    StartLoc = $"{participant1.Fname} {participant1.Name}",
                    EndLoc = $"{participant2.Fname} {participant2.Name}",
                    Date = DateOnly.FromDateTime(datePicker?.SelectedDate?.DateTime ?? DateTime.Today),
                    Success = null
                };

                App.DbContext.RustyMissions.Add(duel);
                App.DbContext.SaveChanges();

                RefreshMainWindowData();

                ShowValidationError("Дуэль успешно добавлена!");
                Close();
            }
            catch (Exception ex)
            {
                ShowValidationError($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void ShowValidationError(string message)
        {
            var errorWindow = new Window
            {
                Title = "Ошибка",
                Width = 300,
                Height = 150,
                Background = Avalonia.Media.Brushes.DarkSlateGray,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel
            {
                Margin = new Avalonia.Thickness(20)
            };

            var textBlock = new TextBlock
            {
                Text = message,
                Foreground = Avalonia.Media.Brushes.White,
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };

            var button = new Button
            {
                Content = "OK",
                Background = Avalonia.Media.Brushes.Green,
                Foreground = Avalonia.Media.Brushes.White,
                Margin = new Avalonia.Thickness(0, 20, 0, 0),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };

            button.Click += (s, e) => errorWindow.Close();

            stackPanel.Children.Add(textBlock);
            stackPanel.Children.Add(button);
            errorWindow.Content = stackPanel;

            errorWindow.ShowDialog(this);
        }
    }
}