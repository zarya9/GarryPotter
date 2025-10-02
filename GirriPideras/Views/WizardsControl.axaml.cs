using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.VisualTree;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace GirriPideras.Views
{
    public partial class WizardsControl : UserControl
    {
        private MainWindowViewModel? viewModel;
        private DataGrid? wizardsGrid;

        public static IMultiValueConverter AvatarConverter { get; } = new AvatarConverterClass();
        public static IMultiValueConverter FacultyEmblemConverter { get; } = new FacultyEmblemConverterClass();
        public static IMultiValueConverter FacultyColorConverter { get; } = new FacultyColorConverterClass();
        public static IValueConverter FacultyColorSingleConverter { get; } = new FacultyColorSingleConverterClass();
        public static LoyaltyColorConverterClass LoyaltyColorConverter { get; } = new LoyaltyColorConverterClass();
        public static IValueConverter EmblemUrlConverter { get; } = new EmblemUrlConverterClass();

        public WizardsControl()
        {
            InitializeComponent();
            wizardsGrid = this.FindControl<DataGrid>("WizardsGrid");
        }

        private void InitializeComponent()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            viewModel = DataContext as MainWindowViewModel;
        }

        private void OnAddClick(object? sender, RoutedEventArgs e)
        {
            var editWindow = new EditWizardWindow();
            var parentWindow = this.FindAncestorOfType<Window>();
            if (parentWindow != null)
            {
                editWindow.ShowDialog(parentWindow);
            }
            else
            {
                editWindow.Show();
            }
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (wizardsGrid?.SelectedItem is Wizard selectedWizard)
            {
                try
                {
                    App.DbContext.Wizards.Remove(selectedWizard);
                    App.DbContext.SaveChanges();
                    viewModel?.RefreshData();
                    viewModel?.SetStatusMessage($"Волшебник {selectedWizard.Fname} {selectedWizard.Name} удален");
                }
                catch (Exception ex)
                {
                    viewModel?.SetStatusMessage($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void OnEditClick(object? sender, RoutedEventArgs e)
        {
            if (wizardsGrid?.SelectedItem is Wizard selectedWizard)
            {
                var editWindow = new EditWizardWindow(selectedWizard);
                var parentWindow = this.FindAncestorOfType<Window>();
                if (parentWindow != null)
                {
                    editWindow.ShowDialog(parentWindow);
                }
                else
                {
                    editWindow.Show();
                }
            }
        }

        private void OnWizardSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (wizardsGrid?.SelectedItem is Wizard selectedWizard)
            {
                viewModel?.SetStatusMessage($"Выбран: {selectedWizard.Fname} {selectedWizard.Name}");
                viewModel!.SelectedWizard = selectedWizard;
                
                if (viewModel?.IsAdmin == true)
                {
                    var editButton = this.FindControl<Button>("EditButton");
                    var deleteButton = this.FindControl<Button>("DeleteButton");
                    if (editButton != null) editButton.SetValue(IsVisibleProperty, true);
                    if (deleteButton != null) deleteButton.SetValue(IsVisibleProperty, true);
                }
                
                var assignPointsButton = this.FindControl<Button>("AssignPointsButton");
                if (assignPointsButton != null) assignPointsButton.SetValue(IsVisibleProperty, true);
            }
            else
            {
                var editButton = this.FindControl<Button>("EditButton");
                var deleteButton = this.FindControl<Button>("DeleteButton");
                var assignPointsButton = this.FindControl<Button>("AssignPointsButton");
                if (editButton != null) editButton.SetValue(IsVisibleProperty, false);
                if (deleteButton != null) deleteButton.SetValue(IsVisibleProperty, false);
                if (assignPointsButton != null) assignPointsButton.SetValue(IsVisibleProperty, false);
            }
        }

        private async void OnGridCellEditEnded(object? sender, DataGridCellEditEndedEventArgs e)
        {
            if (viewModel == null)
                return;

            if (wizardsGrid?.SelectedItem is Wizard edited)
            {
                try
                {
                    App.DbContext.Wizards.Update(edited);
                    await App.DbContext.SaveChangesAsync();
                    viewModel.SetStatusMessage($"Изменения сохранены для: {edited.Fname} {edited.Name}");
                }
                catch (Exception ex)
                {
                    viewModel.SetStatusMessage($"Ошибка сохранения: {ex.Message}");
                }
            }
        }

        private void OnAssignPointsClick(object? sender, RoutedEventArgs e)
        {
            if (wizardsGrid?.SelectedItem is Wizard selectedWizard)
            {
                var assignPointsWindow = new AssignPointsWindow(selectedWizard);
                var parentWindow = this.FindAncestorOfType<Window>();
                
                if (parentWindow != null)
                {
                    assignPointsWindow.ShowDialog(parentWindow);
                }
                else
                {
                    assignPointsWindow.Show();
                }
            }
            
            viewModel?.RefreshData();
        }
    }

    public class AvatarConverterClass : IMultiValueConverter
    {
        public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Count > 0 && values[0] is string avatarUrl && !string.IsNullOrEmpty(avatarUrl))
            {
                try
                {
                    return new Bitmap(avatarUrl);
                }
                catch
                {

                }
            }
            
            try
            {
                using var stream = AssetLoader.Open(new Uri("avares://GirriPideras/Assets/avalonia-logo.ico"));
                return new Bitmap(stream);
            }
            catch
            {
                return null;
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class FacultyEmblemConverterClass : IMultiValueConverter
    {
        public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Count > 0 && values[0] is string emblemUrl && !string.IsNullOrEmpty(emblemUrl))
            {
                try
                {
                    var fullUrl = emblemUrl.StartsWith("/") ? $"avares://GirriPideras{emblemUrl}" : emblemUrl;
                    using var stream = AssetLoader.Open(new Uri(fullUrl));
                    return new Bitmap(stream);
                }
                catch
                {

                }
            }
            
            try
            {
                using var stream = AssetLoader.Open(new Uri("avares://GirriPideras/Assets/Emblems/gryffindor.png"));
                return new Bitmap(stream);
            }
            catch
            {
                try
                {
                    using var stream = AssetLoader.Open(new Uri("avares://GirriPideras/Assets/avalonia-logo.ico"));
                    return new Bitmap(stream);
                }
                catch
                {
                    return null;
                }
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class FacultyColorConverterClass : IMultiValueConverter
    {
        public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values == null || values.Count == 0 || values[0] == null)
                return Avalonia.Media.Brushes.White;

            var colorCode = values[0]?.ToString();
            
            return colorCode?.ToLower() switch
            {
                "gryffindor" or "гриффиндор" => Avalonia.Media.Brushes.Crimson,
                "slytherin" or "слизерин" => Avalonia.Media.Brushes.DarkGreen,
                "ravenclaw" or "когтевран" => Avalonia.Media.Brushes.DarkBlue,
                "hufflepuff" or "пуффендуй" => Avalonia.Media.Brushes.Gold,
                _ => Avalonia.Media.Brushes.White
            };
        }

        public object[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class FacultyColorSingleConverterClass : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
                return Avalonia.Media.Brushes.White;
            var colorCode = value.ToString();
            
            return colorCode?.ToLower() switch
            {
                "gryffindor" or "гриффиндор" => Avalonia.Media.Brushes.Crimson,
                "slytherin" or "слизерин" => Avalonia.Media.Brushes.DarkGreen,
                "ravenclaw" or "когтевран" => Avalonia.Media.Brushes.DarkBlue,
                "hufflepuff" or "пуффендуй" => Avalonia.Media.Brushes.Gold,
                _ => Avalonia.Media.Brushes.White
            };
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class LoyaltyColorConverterClass : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
                return Avalonia.Media.Brushes.Gray;

            var loyaltyName = value.ToString()?.ToLower();
            
            return loyaltyName switch
            {
                "союзник" or "ally" => Avalonia.Media.Brushes.DarkRed,
                "враг" or "enemy" => Avalonia.Media.Brushes.DarkGreen,
                "нейтралитет" or "neutral" => Avalonia.Media.Brushes.DarkBlue,
                _ => Avalonia.Media.Brushes.Gray
            };
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class EmblemUrlConverterClass : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string emblemUrl && !string.IsNullOrEmpty(emblemUrl))
            {
                if (emblemUrl.StartsWith("avares://"))
                {
                    return emblemUrl;
                }
                if (emblemUrl.StartsWith("/"))
                {
                    return $"avares://GirriPideras{emblemUrl}";
                }
                return $"avares://GirriPideras/{emblemUrl}";
            }
            return "/Assets/avalonia-logo.ico";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

