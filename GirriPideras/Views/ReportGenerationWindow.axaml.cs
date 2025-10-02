using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using GirriPideras.Services;
using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace GirriPideras.Views
{
    public partial class ReportGenerationWindow : Window
    {
        private MainWindowViewModel? viewModel;
        private ReportService? reportService;

        public ReportGenerationWindow()
        {
            InitializeComponent();
            viewModel = new MainWindowViewModel();
            viewModel.RefreshData();
            DataContext = viewModel;
            reportService = new ReportService(App.DbContext);
        }

        private void InitializeComponent()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }

        private async void OnGenerateClick(object? sender, RoutedEventArgs e)
        {
            if (reportService == null) return;

            try
            {
 
                var options = new FilePickerSaveOptions
                {
                    Title = "Сохранить PDF отчет",
                    DefaultExtension = "pdf",
                    FileTypeChoices = new[]
                    {
                        new FilePickerFileType("PDF файлы")
                        {
                            Patterns = new[] { "*.pdf" }
                        }
                    }
                };

                var result = await StorageProvider.SaveFilePickerAsync(options);
                if (result == null) return;

                var filePath = result.Path.LocalPath;
                if (string.IsNullOrEmpty(filePath))
                {
                    ShowValidationError("Не удалось получить путь к файлу!");
                    return;
                }
                
                System.Diagnostics.Debug.WriteLine($"Создание PDF отчета: {filePath}");
                await reportService.GeneratePdfReportAsync(filePath);
                
                ShowValidationError($"PDF отчет успешно создан!\nФайл: {filePath}");
                Close();
            }
            catch (Exception ex)
            {
                ShowValidationError($"Ошибка создания отчета: {ex.Message}");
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
