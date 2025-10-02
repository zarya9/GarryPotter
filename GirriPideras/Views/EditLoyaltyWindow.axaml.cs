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
    public partial class EditLoyaltyWindow : Window
    {
        private MainWindowViewModel? viewModel;

        public EditLoyaltyWindow()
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

        private void Save_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                var wizardComboBox = this.FindControl<ComboBox>("WizardComboBox");
                var loyaltyComboBox = this.FindControl<ComboBox>("LoyaltyComboBox");
                var darkMarkCheckBox = this.FindControl<CheckBox>("DarkMarkCheckBox");

                if (wizardComboBox?.SelectedItem is not Wizard selectedWizard)
                {
                    ShowValidationError("Выберите волшебника!");
                    return;
                }

                if (loyaltyComboBox?.SelectedItem is not VolandemortLoyality selectedLoyalty)
                {
                    ShowValidationError("Выберите уровень лояльности!");
                    return;
                }

                selectedWizard.DarkMark = darkMarkCheckBox?.IsChecked ?? false;
                selectedWizard.Vlid = selectedLoyalty.IdVl;
                App.DbContext.SaveChanges();

                if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                {
                    var mainWindow = desktop.MainWindow as MainWindow;
                    var mainViewModel = mainWindow?.DataContext as MainWindowViewModel;
                    mainViewModel?.RefreshData();
                    var loyaltiesControl = mainWindow?.FindControl<LoyaltiesControl>("LoyaltiesControl");
                    if (loyaltiesControl?.DataContext is MainWindowViewModel loyaltiesViewModel)
                    {
                        loyaltiesViewModel.RefreshData();
                    }
                }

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
