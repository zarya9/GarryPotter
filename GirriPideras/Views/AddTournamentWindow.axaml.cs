using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using System;
using System.Linq;
using Avalonia.Controls.ApplicationLifetimes;

namespace GirriPideras.Views
{
    public partial class AddTournamentWindow : Window
    {
        private MainWindowViewModel? viewModel;

        public AddTournamentWindow()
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

        private void OnSaveClick(object? sender, RoutedEventArgs e)
        {
            try
            {
                var tournamentNameBox = this.FindControl<TextBox>("TournamentNameTextBox");
                var participantsListBox = this.FindControl<ListBox>("ParticipantsListBox");

                if (string.IsNullOrWhiteSpace(tournamentNameBox?.Text))
                {
                    ShowValidationError("Введите название турнира!");
                    return;
                }

                var selectedParticipants = participantsListBox?.SelectedItems?.Cast<Wizard>().ToList();
                if (selectedParticipants == null || selectedParticipants.Count < 2)
                {
                    ShowValidationError("Выберите минимум 2 участника!");
                    return;
                }

                var tournament = new RustyMission
                {
                    Title = tournamentNameBox.Text,
                    StartLoc = $"Турнир: {tournamentNameBox.Text}",
                    EndLoc = $"Участников: {selectedParticipants.Count}",
                    Date = DateOnly.FromDateTime(DateTime.Today),
                    Success = null
                };

                App.DbContext.RustyMissions.Add(tournament);
                App.DbContext.SaveChanges();

                RefreshMainWindowData();

                ShowValidationError("Турнир успешно добавлен!");
                Close();
            }
            catch (Exception ex)
            {
                ShowValidationError($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void OnCancelClick(object? sender, RoutedEventArgs e)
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

        private void ShowValidationError(string message)
        {
            var errorWindow = new Window
            {
                Title = "Информация",
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Children =
                    {
                        new TextBlock
                        {
                            Text = message,
                            Margin = new Thickness(16),
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        },
                        new Button
                        {
                            Content = "OK",
                            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                            Margin = new Thickness(10)
                        }
                    }
                }
            };

            var okButton = (Button)((StackPanel)errorWindow.Content).Children[1];
            okButton.Click += (s, e) => errorWindow.Close();

            errorWindow.ShowDialog(this);
        }
    }
}
