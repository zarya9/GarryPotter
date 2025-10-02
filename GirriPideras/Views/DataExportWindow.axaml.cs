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
    public partial class DataExportWindow : Window
    {
        private MainWindowViewModel? viewModel;
            private ReportService? reportService;

        public DataExportWindow()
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

        private async void OnExportClick(object? sender, RoutedEventArgs e)
        {
            if (reportService == null) return;

            try
            {
                var formatCombo = this.FindControl<ComboBox>("ExportFormatComboBox");
                var selectedText = (formatCombo?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "CSV";

                FilePickerSaveOptions options;
                string filePath;

                switch (selectedText.ToUpperInvariant())
                {
                    case "PDF":
                        options = new FilePickerSaveOptions
                        {
                            Title = "Сохранить PDF отчет",
                            DefaultExtension = "pdf",
                            FileTypeChoices = new[] { new FilePickerFileType("PDF файлы") { Patterns = new[] { "*.pdf" } } }
                        };
                        {
                            var result = await StorageProvider.SaveFilePickerAsync(options);
                            if (result == null) return;
                            filePath = result.Path.LocalPath;
                            await reportService.GeneratePdfReportAsync(filePath);
                            ShowValidationError($"PDF отчет успешно создан!\nФайл: {filePath}");
                        }
                        break;
                    case "EXCEL":
                        options = new FilePickerSaveOptions
                        {
                            Title = "Сохранить Excel файл",
                            DefaultExtension = "xlsx",
                            FileTypeChoices = new[] { new FilePickerFileType("Excel файлы") { Patterns = new[] { "*.xlsx" } } }
                        };
                        {
                            var result = await StorageProvider.SaveFilePickerAsync(options);
                            if (result == null) return;
                            filePath = result.Path.LocalPath;
                            await reportService.GenerateExcelReportAsync(filePath);
                            ShowValidationError($"Excel файл успешно создан!\nФайл: {filePath}");
                        }
                        break;
                    case "JSON":
                        options = new FilePickerSaveOptions
                        {
                            Title = "Сохранить JSON файл",
                            DefaultExtension = "json",
                            FileTypeChoices = new[] { new FilePickerFileType("JSON файлы") { Patterns = new[] { "*.json" } } }
                        };
                        {
                            var result = await StorageProvider.SaveFilePickerAsync(options);
                            if (result == null) return;
                            filePath = result.Path.LocalPath;
                            await reportService.GenerateJsonReportAsync(filePath);
                            ShowValidationError($"JSON файл успешно создан!\nФайл: {filePath}");
                        }
                        break;
                    case "CSV":
                    default:
                        options = new FilePickerSaveOptions
                        {
                            Title = "Сохранить CSV файл",
                            DefaultExtension = "csv",
                            FileTypeChoices = new[] { new FilePickerFileType("CSV файлы") { Patterns = new[] { "*.csv" } } }
                        };
                        {
                            var result = await StorageProvider.SaveFilePickerAsync(options);
                            if (result == null) return;
                            filePath = result.Path.LocalPath;
                            await reportService.GenerateCsvReportAsync(filePath);
                            ShowValidationError($"CSV файл успешно создан!\nФайл: {filePath}");
                        }
                        break;
                }
                Close();
            }
            catch (Exception ex)
            {
                ShowValidationError($"Ошибка экспорта данных: {ex.Message}");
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

