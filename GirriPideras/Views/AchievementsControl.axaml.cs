using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using System;

namespace GirriPideras.Views
{
    public partial class AchievementsControl : UserControl
    {
        private MainWindowViewModel? viewModel;
        private DataGrid? achievementsGrid;

        public AchievementsControl()
        {
            InitializeComponent();
            
            achievementsGrid = this.FindControl<DataGrid>("achievementsGrid");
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
            var editWindow = new EditAchievementWindow();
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
            if (achievementsGrid?.SelectedItem is Achievment selectedAchievement)
            {
                try
                {
                    App.DbContext.Achievments.Remove(selectedAchievement);
                    App.DbContext.SaveChanges();
                    viewModel?.RefreshData();
                    viewModel?.SetStatusMessage($"Достижение {selectedAchievement.Name} удалено");
                }
                catch (Exception ex)
                {
                    viewModel?.SetStatusMessage($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void OnEditClick(object? sender, RoutedEventArgs e)
        {
            if (achievementsGrid?.SelectedItem is Achievment selectedAchievement)
            {
                var editWindow = new EditAchievementWindow(selectedAchievement);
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

        private void OnAchievementSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (achievementsGrid?.SelectedItem is Achievment selectedAchievement)
            {
                viewModel?.SetStatusMessage($"Выбрано: {selectedAchievement.Name}");
                viewModel!.SelectedAchievement = selectedAchievement;
                
                if (viewModel?.IsAdmin == true)
                {
                    var editButton = this.FindControl<Button>("EditButton");
                    var deleteButton = this.FindControl<Button>("DeleteButton");
                if (editButton != null) editButton.SetValue(IsVisibleProperty, true);
                if (deleteButton != null) deleteButton.SetValue(IsVisibleProperty, true);
                }
            }
            else
            {
                var editButton = this.FindControl<Button>("EditButton");
                var deleteButton = this.FindControl<Button>("DeleteButton");
                if (editButton != null) editButton.SetValue(IsVisibleProperty, false);
                if (deleteButton != null) deleteButton.SetValue(IsVisibleProperty, false);
            }
        }

        private async void OnGridCellEditEnded(object? sender, DataGridCellEditEndedEventArgs e)
        {
            if (viewModel == null)
                return;

            if (achievementsGrid?.SelectedItem is Achievment edited)
            {
                try
                {
                    App.DbContext.Achievments.Update(edited);
                    await App.DbContext.SaveChangesAsync();
                    viewModel.SetStatusMessage($"Сохранено: {edited.Name}");
                }
                catch (Exception ex)
                {
                    viewModel.SetStatusMessage($"Ошибка сохранения: {ex.Message}");
                }
            }
        }
    }
}

