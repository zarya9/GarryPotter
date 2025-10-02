using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Controls.ApplicationLifetimes;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace GirriPideras.Views
{
    public partial class RatingsControl : UserControl
    {
        private MainWindowViewModel? viewModel;
        private DataGrid? ratingsGrid;

        public RatingsControl()
        {
            InitializeComponent();
            ratingsGrid = this.FindControl<DataGrid>("RatingsGrid");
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
            var addRatingWindow = new EditRatingWindow();
            addRatingWindow.Show();
            viewModel?.RefreshData();
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (viewModel != null && ratingsGrid?.SelectedItem is Rating selectedRating)
            {
                try
                {
                    var ratingToDelete = App.DbContext.Ratings.FirstOrDefault(r => r.IdRating == selectedRating.IdRating);
                    if (ratingToDelete != null)
                    {
                        App.DbContext.Ratings.Remove(ratingToDelete);
                        App.DbContext.SaveChanges();
                        viewModel.RefreshData();
                        viewModel.SetStatusMessage($"Рейтинг для {selectedRating.Wizard?.Fname} {selectedRating.Wizard?.Name} удален");
                    }
                }
                catch (Exception ex)
                {
                    viewModel.SetStatusMessage($"Ошибка при удалении: {ex.Message}");
                }
            }
            else
            {
                viewModel?.SetStatusMessage("Выберите рейтинг для удаления");
            }
        }

        private void OnEditClick(object? sender, RoutedEventArgs e)
        {
            if (ratingsGrid?.SelectedItem is Rating selectedRating)
            {
                var editRatingWindow = new EditRatingWindow(selectedRating);
                editRatingWindow.Show();
                viewModel?.RefreshData();
            }
            else
            {
                viewModel?.SetStatusMessage("Выберите рейтинг для редактирования");
            }
        }

        private void OnRatingSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (ratingsGrid?.SelectedItem is Rating selectedRating)
            {
                viewModel?.SetStatusMessage($"Выбран рейтинг: {selectedRating.Rating1} для {selectedRating.Wizard?.Fname} {selectedRating.Wizard?.Name}");
            }
        }

        private void OnRatingDoubleClick(object? sender, RoutedEventArgs e)
        {
            if (ratingsGrid?.SelectedItem is Rating selectedRating)
            {
                OnEditClick(sender, e);
            }
        }
    }
}

